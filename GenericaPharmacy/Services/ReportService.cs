using System.Data;
using System.Globalization;
using System.Text;

namespace GenericaPharmacy;

public static class ReportService
{
    public const string PerCategory = "per-category";
    public const string PerSupplier = "per-supplier";
    public const string PerQuantity = "per-quantity";
    public const string Expired = "expired";
    public const string Approaching = "approaching-expiration";

    public static IEnumerable<ComboItem> Available() => new[]
    {
        new ComboItem("List of medicine per category", PerCategory),
        new ComboItem("List of medicine per supplier name", PerSupplier),
        new ComboItem("List of medicine per total quantity", PerQuantity),
        new ComboItem("List of expired medicine", Expired),
        new ComboItem("List of medicines approaching expiration (5 months)", Approaching),
    };

    public static DataTable Build(string key, PharmacyRepository repo) => key switch
    {
        PerSupplier => BuildPerSupplier(repo),
        PerQuantity => BuildPerQuantity(repo),
        Expired => BuildExpired(repo),
        Approaching => BuildApproaching(repo),
        _ => BuildPerCategory(repo),
    };

    private static DataTable BuildPerCategory(PharmacyRepository repo)
    {
        var table = new DataTable();
        table.Columns.Add("Category", typeof(string));
        table.Columns.Add("Medicine ID", typeof(string));
        table.Columns.Add("Medicine", typeof(string));
        table.Columns.Add("Supplier", typeof(string));
        table.Columns.Add("Price (" + Theme.CurrencySymbol + ")", typeof(decimal));
        table.Columns.Add("Total quantity", typeof(int));

        foreach (Medicine m in repo.Medicines.OrderBy(m => m.Category).ThenBy(m => m.Name))
        {
            table.Rows.Add(m.Category, m.Id, m.DisplayName, repo.SupplierName(m.SupplierId), m.Price, m.Quantity);
        }
        return table;
    }

    private static DataTable BuildPerSupplier(PharmacyRepository repo)
    {
        var table = new DataTable();
        table.Columns.Add("Supplier", typeof(string));
        table.Columns.Add("Supplier ID", typeof(string));
        table.Columns.Add("Medicine ID", typeof(string));
        table.Columns.Add("Medicine", typeof(string));
        table.Columns.Add("Category", typeof(string));
        table.Columns.Add("Total quantity", typeof(int));

        foreach (Medicine m in repo.Medicines.OrderBy(m => repo.SupplierName(m.SupplierId)).ThenBy(m => m.Name))
        {
            table.Rows.Add(repo.SupplierName(m.SupplierId), m.SupplierId, m.Id, m.DisplayName, m.Category, m.Quantity);
        }
        return table;
    }

    private static DataTable BuildPerQuantity(PharmacyRepository repo)
    {
        var table = new DataTable();
        table.Columns.Add("Medicine ID", typeof(string));
        table.Columns.Add("Medicine", typeof(string));
        table.Columns.Add("Category", typeof(string));
        table.Columns.Add("Supplier", typeof(string));
        table.Columns.Add("Total quantity", typeof(int));

        foreach (Medicine m in repo.Medicines.OrderByDescending(m => m.Quantity).ThenBy(m => m.Name))
        {
            table.Rows.Add(m.Id, m.DisplayName, m.Category, repo.SupplierName(m.SupplierId), m.Quantity);
        }
        return table;
    }

    private static DataTable BuildExpired(PharmacyRepository repo)
    {
        var table = new DataTable();
        table.Columns.Add("Medicine ID", typeof(string));
        table.Columns.Add("Medicine", typeof(string));
        table.Columns.Add("Category", typeof(string));
        table.Columns.Add("Total quantity", typeof(int));
        table.Columns.Add("Date of expiration", typeof(DateTime));
        table.Columns.Add("Days expired", typeof(int));

        foreach (Medicine m in repo.Medicines
                     .Where(m => m.ExpiryStatus == ExpiryStatuses.Expired)
                     .OrderBy(m => m.ExpiryDate))
        {
            table.Rows.Add(m.Id, m.DisplayName, m.Category, m.Quantity, m.ExpiryDate!.Value, -m.DaysToExpiry!.Value);
        }
        return table;
    }

    private static DataTable BuildApproaching(PharmacyRepository repo)
    {
        var table = new DataTable();
        table.Columns.Add("Medicine ID", typeof(string));
        table.Columns.Add("Medicine", typeof(string));
        table.Columns.Add("Category", typeof(string));
        table.Columns.Add("Total quantity", typeof(int));
        table.Columns.Add("Date of expiration", typeof(DateTime));
        table.Columns.Add("Days left", typeof(int));

        foreach (Medicine m in repo.Medicines
                     .Where(m => m.ExpiryStatus == ExpiryStatuses.Approaching)
                     .OrderBy(m => m.ExpiryDate))
        {
            table.Rows.Add(m.Id, m.DisplayName, m.Category, m.Quantity, m.ExpiryDate!.Value, m.DaysToExpiry!.Value);
        }
        return table;
    }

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