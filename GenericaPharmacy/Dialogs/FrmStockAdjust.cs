namespace GenericaPharmacy;

/// <summary>Record a stock in or a stock out for one medicine.</summary>
public partial class FrmStockAdjust : Form
{
    private const int ModeStockIn = 0;
    private const int ModeStockOut = 1;

    private readonly PharmacyRepository _repo = PharmacyRepository.Instance;

    public string MedicineId { get; private set; } = string.Empty;
    public int OldQuantity { get; private set; }
    public bool IsStockIn { get; private set; } = true;
    public int Quantity { get; private set; }
    public DateTime TransactionDate { get; private set; } = DateTime.Today;
    public int NewReorderLevel { get; private set; }

    public FrmStockAdjust() : this(true)
    {
    }

    public FrmStockAdjust(bool stockIn)
    {
        InitializeComponent();

        foreach (Medicine m in _repo.Medicines.OrderBy(m => m.Name))
            cmbMedicine.Items.Add(new ComboItem($"{m.DisplayName} ({m.Id})", m.Id));

        cmbMode.Items.Add("Stock in");
        cmbMode.Items.Add("Stock out");

        // No future dates
        dtpDate.Value = DateTime.Today;
        dtpDate.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1);

        cmbMedicine.SelectedIndexChanged += (_, _) => MedicineChanged();
        cmbMode.SelectedIndexChanged += (_, _) => ModeChanged();
        numAmount.ValueChanged += (_, _) => UpdatePreview();

        cmbMode.SelectedIndex = stockIn ? ModeStockIn : ModeStockOut;
        if (cmbMedicine.Items.Count > 0)
            cmbMedicine.SelectedIndex = 0;
    }

    private bool StockInSelected => cmbMode.SelectedIndex == ModeStockIn;

    private Medicine? SelectedMedicine()
    {
        if (cmbMedicine.SelectedItem is not ComboItem item || item.Value == null) return null;
        return _repo.FindMedicine(item.Value);
    }

    private void MedicineChanged()
    {
        Medicine? medicine = SelectedMedicine();
        if (medicine == null) return;

        lblCurrent.Text = $"Current quantity: {medicine.Quantity:N0}";
        numReorder.Value = Math.Clamp(medicine.ReorderLevel, (int)numReorder.Minimum, (int)numReorder.Maximum);
        UpdatePreview();
    }

    private void ModeChanged()
    {
        string title = StockInSelected ? "Stock in" : "Stock out";
        Text = title;
        lblHeader.Text = title;
        lblDate.Text = StockInSelected ? "DATE IN" : "DATE OUT";
        UpdatePreview();
    }

    private int ComputeQuantity(Medicine medicine) => StockInSelected
        ? medicine.Quantity + (int)numAmount.Value
        : medicine.Quantity - (int)numAmount.Value;

    private void UpdatePreview()
    {
        lblError.Text = string.Empty;

        Medicine? medicine = SelectedMedicine();
        if (medicine == null)
        {
            lblPreview.Text = "New quantity: -";
            return;
        }

        int result = ComputeQuantity(medicine);
        if (result < 0)
        {
            lblPreview.ForeColor = Theme.Danger;
            lblPreview.Text = "New quantity: not possible";
            lblError.Text = $"You only have {medicine.Quantity:N0} in stock.";
        }
        else
        {
            lblPreview.ForeColor = Theme.Primary;
            lblPreview.Text = $"New quantity: {result:N0}";
        }
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        Medicine? medicine = SelectedMedicine();
        if (medicine == null)
        {
            lblError.Text = "Please choose a medicine.";
            cmbMedicine.Focus();
            return;
        }

        int amount = (int)numAmount.Value;
        int reorder = (int)numReorder.Value;

        if (amount == 0 && reorder == medicine.ReorderLevel)
        {
            lblError.Text = "Please enter the quantity.";
            numAmount.Focus();
            return;
        }

        if (ComputeQuantity(medicine) < 0)
        {
            lblError.Text = $"You cannot take out more than the {medicine.Quantity:N0} in stock.";
            numAmount.Focus();
            return;
        }

        MedicineId = medicine.Id;
        OldQuantity = medicine.Quantity;
        IsStockIn = StockInSelected;
        Quantity = amount;
        TransactionDate = dtpDate.Value.Date;
        NewReorderLevel = reorder;
        DialogResult = DialogResult.OK;
    }
}