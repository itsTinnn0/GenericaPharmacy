using System.Data;
using System.Globalization;
using System.Text;
using Microsoft.Data.SqlClient;

namespace GenericaPharmacy;

public static class ReportService
{
    public const string InventorySummary = "inventory-summary";
    public const string LowStock = "low-stock";
    public const string ExpiryWatch = "expiry-watch";
    public const string SupplierDirectory = "supplier-directory";
    public const string SalesByDay = "sales-by-day";
    public const string StockHistory = "stock-history";

    public static IEnumerable<ComboItem> Available() => new[]
    {
        new ComboItem("Inventory summary", InventorySummary),
        new ComboItem("Low and out-of-stock medicines", LowStock),
        new ComboItem("Expiry watch (expired + next 90 days)", ExpiryWatch),
        new ComboItem("Supplier directory", SupplierDirectory),
        new ComboItem("Sales by day (last 30 days)", SalesByDay),
        new ComboItem("Stock history (last 30 days)", StockHistory),
    };

    public static DataTable Build(string key, PharmacyRepository repo) => key switch
    {
        LowStock => BuildLowStock(repo),
        ExpiryWatch => BuildExpiryWatch(repo),
        SupplierDirectory => BuildSuppliers(repo),
        SalesByDay => BuildSalesByDay(),
        StockHistory => BuildStockHistory(),
        _ => BuildInventory(repo),
    };

    private static DataTable BuildInventory(PharmacyRepository repo)
    {
        var table = new DataTable();
        table.Columns.Add("ID", typeof(string));
        table.Columns.Add("Medicine", typeof(string));
        table.Columns.Add("Category", typeof(string));
        table.Columns.Add("Supplier", typeof(string));
        table.Columns.Add("Quantity", typeof(int));
        table.Columns.Add("Unit price (" + Theme.CurrencySymbol + ")", typeof(decimal));
        table.Columns.Add("Stock value (" + Theme.CurrencySymbol + ")", typeof(decimal));
        table.Columns.Add("Expiry date", typeof(DateTime));

        foreach (Medicine m in repo.Medicines.OrderBy(m => m.Id))
        {
            table.Rows.Add(m.Id, m.DisplayName, m.Category, repo.SupplierName(m.SupplierId),
                m.Quantity, m.Price, m.Quantity * m.Price, ToDbValue(m.ExpiryDate));
        }
        return table;
    }

    private static DataTable BuildLowStock(PharmacyRepository repo)
    {
        var table = new DataTable();
        table.Columns.Add("ID", typeof(string));
        table.Columns.Add("Medicine", typeof(string));
        table.Columns.Add("Category", typeof(string));
        table.Columns.Add("Supplier", typeof(string));
        table.Columns.Add("Quantity", typeof(int));
        table.Columns.Add("Reorder level", typeof(int));
        table.Columns.Add("Status", typeof(string));

        IEnumerable<Medicine> rows = repo.Medicines
            .Where(m => m.StockStatus != StockStatuses.InStock)
            .OrderBy(m => m.Quantity)
            .ThenBy(m => m.Id);

        foreach (Medicine m in rows)
        {
            table.Rows.Add(m.Id, m.DisplayName, m.Category, repo.SupplierName(m.SupplierId),
                m.Quantity, m.ReorderLevel, m.StockStatus);
        }
        return table;
    }

    private static DataTable BuildExpiryWatch(PharmacyRepository repo)
    {
        var table = new DataTable();
        table.Columns.Add("ID", typeof(string));
        table.Columns.Add("Medicine", typeof(string));
        table.Columns.Add("Category", typeof(string));
        table.Columns.Add("Quantity", typeof(int));
        table.Columns.Add("Expiry date", typeof(DateTime));
        table.Columns.Add("Days left", typeof(int));
        table.Columns.Add("Status", typeof(string));

        IEnumerable<Medicine> rows = repo.Medicines
            .Where(m => m.DaysToExpiry.HasValue && m.DaysToExpiry.Value <= 90)
            .OrderBy(m => m.ExpiryDate)
            .ThenBy(m => m.Id);

        foreach (Medicine m in rows)
        {
            table.Rows.Add(m.Id, m.DisplayName, m.Category, m.Quantity,
                ToDbValue(m.ExpiryDate), m.DaysToExpiry!.Value, m.ExpiryStatus);
        }
        return table;
    }

    private static DataTable BuildSuppliers(PharmacyRepository repo)
    {
        var table = new DataTable();
        table.Columns.Add("ID", typeof(string));
        table.Columns.Add("Supplier", typeof(string));
        table.Columns.Add("Contact person", typeof(string));
        table.Columns.Add("Phone", typeof(string));
        table.Columns.Add("Email", typeof(string));
        table.Columns.Add("Medicines", typeof(int));
        table.Columns.Add("Status", typeof(string));

        foreach (Supplier s in repo.Suppliers.OrderBy(s => s.Id))
        {
            table.Rows.Add(s.Id, s.Name, s.ContactPerson, s.Phone, s.Email,
                repo.MedicineCountForSupplier(s.Id), s.IsActive ? "Active" : "Inactive");
        }
        return table;
    }

    // ---------- sales and stock history (from SQL Server) ----------

    private static DataTable BuildSalesByDay()
    {
        string peso = Theme.CurrencySymbol;
        return Query(
            "SELECT CAST(s.SoldAt AS date) AS [Date], " +
            "       COUNT(*) AS [Sales], " +
            "       SUM(s.Subtotal) AS [Gross (" + peso + ")], " +
            "       SUM(s.DiscountAmount) AS [Senior/PWD discounts (" + peso + ")], " +
            "       SUM(s.Total) AS [Net sales (" + peso + ")] " +
            "FROM dbo.Sales s " +
            "WHERE s.SoldAt >= DATEADD(day, -29, CAST(SYSDATETIME() AS date)) " +
            "GROUP BY CAST(s.SoldAt AS date) " +
            "ORDER BY [Date] DESC;");
    }

    private static DataTable BuildStockHistory()
    {
        return Query(
            "SELECT FORMAT(sm.CreatedAt, 'yyyy-MM-dd HH:mm') AS [Date and time], " +
            "       sm.MedicineId AS [ID], " +
            "       m.Name + CASE WHEN m.Dosage = N'' THEN N'' ELSE N' ' + m.Dosage END AS [Medicine], " +
            "       sm.Reason AS [Reason], " +
            "       sm.QuantityChange AS [Change], " +
            "       u.FullName AS [By], " +
            "       sm.Note AS [Note] " +
            "FROM dbo.StockMovements sm " +
            "JOIN dbo.Medicines m ON m.Id = sm.MedicineId " +
            "JOIN dbo.Users u ON u.UserId = sm.UserId " +
            "WHERE sm.CreatedAt >= DATEADD(day, -29, CAST(SYSDATETIME() AS date)) " +
            "ORDER BY sm.CreatedAt DESC, sm.MovementId DESC;");
    }

    private static DataTable Query(string sql)
    {
        var table = new DataTable();
        try
        {
            using SqlConnection connection = Db.Open();
            using SqlCommand command = connection.CreateCommand();
            command.CommandText = sql;
            using var adapter = new SqlDataAdapter(command);
            adapter.Fill(table);
        }
        catch (SqlException ex)
        {
            table = new DataTable();
            table.Columns.Add("Message", typeof(string));
            table.Rows.Add("This report could not be loaded: " + ex.Message);
        }
        return table;
    }

    private static object ToDbValue(DateTime? value) => value.HasValue ? value.Value : DBNull.Value;

    // ---------- CSV ----------

    public static string ToCsv(DataTable table)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(",", table.Columns.Cast<DataColumn>().Select(c => Escape(c.ColumnName))));
        foreach (DataRow row in table.Rows)
            sb.AppendLine(string.Join(",", row.ItemArray.Select(v => Escape(FormatValue(v)))));
        return sb.ToString();
    }

    private static string FormatValue(object? value) => value switch
    {
        null => string.Empty,
        DBNull => string.Empty,
        DateTime d => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        decimal m => m.ToString("0.00", CultureInfo.InvariantCulture),
        string s => NeutraliseFormula(s),
        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString() ?? string.Empty,
    };

    private static string NeutraliseFormula(string text) =>
        text.Length > 0 && "=+-@".IndexOf(text[0]) >= 0 ? "'" + text : text;

    private static string Escape(string text) =>
        text.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0
            ? "\"" + text.Replace("\"", "\"\"") + "\""
            : text;
}