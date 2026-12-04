using Microsoft.Data.SqlClient;

namespace GenericaPharmacy;

public partial class UcStocks : UserControl, IPage
{
    private readonly PharmacyRepository _repo = PharmacyRepository.Instance;
    private List<StockTransaction> _transactions = new();

    public UcStocks()
    {
        InitializeComponent();
        UiHelpers.AlignRightHeaders(dgvStocks);

        // Ticking or changing a date searches right away
        dtpDateIn.ValueChanged += Filter_Changed;
        dtpDateOut.ValueChanged += Filter_Changed;
    }

    public void RefreshPage()
    {
        try
        {
            _transactions = _repo.GetStockTransactions();
        }
        catch (SqlException ex)
        {
            _transactions = new List<StockTransaction>();
            UiHelpers.Info(FindForm(), "The stock records could not be loaded:\n" + ex.Message);
        }

        ApplyFilters();
        UpdateCards();
    }

    private void Filter_Changed(object? sender, EventArgs e) => ApplyFilters();

    private void ApplyFilters()
    {
        bool searchDateIn = dtpDateIn.Checked;
        bool searchDateOut = dtpDateOut.Checked;
        DateTime dateIn = dtpDateIn.Value.Date;
        DateTime dateOut = dtpDateOut.Value.Date;

        List<StockTransaction> rows = _transactions
            .Where(t => (!searchDateIn && !searchDateOut)
                        || (searchDateIn && t.DateIn.HasValue && t.DateIn.Value.Date == dateIn)
                        || (searchDateOut && t.DateOut.HasValue && t.DateOut.Value.Date == dateOut))
            .ToList();

        dgvStocks.Rows.Clear();
        foreach (StockTransaction t in rows)
        {
            dgvStocks.Rows.Add(
                t.MedicineId,
                t.MedicineName,
                Theme.FormatDate(t.DateIn),
                t.QuantityIn > 0 ? t.QuantityIn.ToString("N0") : "-",
                Theme.FormatDate(t.DateOut),
                t.QuantityOut > 0 ? t.QuantityOut.ToString("N0") : "-",
                t.TotalQuantity.ToString("N0"));
        }

        lblShowing.Text = rows.Count == _transactions.Count
            ? $"Showing all {_transactions.Count} stock records"
            : $"Showing {rows.Count} of {_transactions.Count} stock records";
    }

    private void UpdateCards()
    {
        int units = _repo.Medicines.Sum(m => m.Quantity);
        int low = _repo.Medicines.Count(m => m.StockStatus == StockStatuses.LowStock);
        int outOfStock = _repo.Medicines.Count(m => m.StockStatus == StockStatuses.OutOfStock);

        UiHelpers.SetCard(lblTotalUnits, lblNoteUnits, units.ToString("N0"));
        UiHelpers.SetCard(lblTotalLow, lblNoteLow, low.ToString("N0"));
        UiHelpers.SetCard(lblTotalOut, lblNoteOut, outOfStock.ToString("N0"));
    }

    // ---------- actions ----------

    private void OpenStockDialog(bool stockIn)
    {
        if (_repo.Medicines.Count == 0)
        {
            UiHelpers.Info(FindForm(), "Please add a medicine first (Medicines page).");
            return;
        }

        using var dialog = new FrmStockAdjust(stockIn);
        if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;

        string? error = _repo.SaveStockTransaction(dialog.MedicineId, dialog.OldQuantity, dialog.IsStockIn,
            dialog.Quantity, dialog.TransactionDate, dialog.NewReorderLevel);
        if (error != null)
            UiHelpers.Info(FindForm(), error);

        RefreshPage();
    }

    private void btnStockIn_Click(object? sender, EventArgs e) => OpenStockDialog(true);

    private void btnStockOut_Click(object? sender, EventArgs e) => OpenStockDialog(false);
}