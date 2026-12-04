using Microsoft.Data.SqlClient;

namespace GenericaPharmacy;

public partial class UcSales : UserControl, IPage
{
    private const int DiscountNone = 0;
    private const int DiscountSenior = 1;
    private const int DiscountPwd = 2;
    private const decimal DiscountRate = 0.20m;

    private readonly PharmacyRepository _repo = PharmacyRepository.Instance;
    private readonly List<SaleItem> _cart = new();

    public UcSales()
    {
        InitializeComponent();
        UiHelpers.AlignRightHeaders(dgvCart);

        cmbDiscount.Items.Add("None");
        cmbDiscount.Items.Add("Senior citizen (20%)");
        cmbDiscount.Items.Add("PWD (20%)");
        cmbDiscount.SelectedIndex = DiscountNone;
    }

    public void RefreshPage()
    {
        cmbMedicine.Items.Clear();

        // Only medicines that are in stock and not expired can be sold
        foreach (Medicine m in _repo.Medicines
                     .Where(m => m.Quantity > 0 && m.ExpiryStatus != ExpiryStatuses.Expired)
                     .OrderBy(m => m.Name))
        {
            cmbMedicine.Items.Add(new ComboItem($"{m.DisplayName} - {Theme.Money(m.Price)} ({m.Quantity:N0} left)", m.Id));
        }

        ShowCart();
    }

    // ---------- cart ----------

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        lblError.Text = string.Empty;

        if (cmbMedicine.SelectedItem is not ComboItem selected || selected.Value == null)
        {
            lblError.Text = "Please choose a medicine.";
            cmbMedicine.Focus();
            return;
        }

        Medicine? medicine = _repo.FindMedicine(selected.Value);
        if (medicine == null) return;

        int qty = (int)numQty.Value;
        SaleItem? item = _cart.FirstOrDefault(i => i.MedicineId == medicine.Id);
        int inCart = item == null ? 0 : item.Quantity;

        if (inCart + qty > medicine.Quantity)
        {
            lblError.Text = $"Only {medicine.Quantity:N0} {medicine.DisplayName} left in stock.";
            return;
        }

        if (item == null)
        {
            item = new SaleItem
            {
                MedicineId = medicine.Id,
                MedicineName = medicine.DisplayName,
                Price = medicine.Price,
            };
            _cart.Add(item);
        }
        item.Quantity += qty;

        numQty.Value = 1;
        cmbMedicine.SelectedIndex = -1;
        ShowCart();
    }

    private void dgvCart_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
        if (dgvCart.Rows[e.RowIndex].Tag is not string id) return;

        if (dgvCart.Columns[e.ColumnIndex].Name == colRemove.Name)
        {
            _cart.RemoveAll(i => i.MedicineId == id);
            ShowCart();
        }
    }

    private void ShowCart()
    {
        dgvCart.Rows.Clear();
        foreach (SaleItem item in _cart)
        {
            int index = dgvCart.Rows.Add(item.MedicineName, Theme.Money(item.Price),
                item.Quantity.ToString("N0"), Theme.Money(item.Total));
            dgvCart.Rows[index].Tag = item.MedicineId;
        }
        UpdateTotals();
    }

    // ---------- totals ----------

    private decimal GetSubtotal() => _cart.Sum(i => i.Total);

    private decimal GetDiscount()
    {
        if (cmbDiscount.SelectedIndex == DiscountNone) return 0;
        return Math.Round(GetSubtotal() * DiscountRate, 2);
    }

    private decimal GetTotal() => GetSubtotal() - GetDiscount();

    private void UpdateTotals()
    {
        decimal total = GetTotal();
        int pieces = _cart.Sum(i => i.Quantity);

        UiHelpers.SetCard(lblTotalItems, lblNoteItems, pieces.ToString("N0"));
        UiHelpers.SetCard(lblTotalSubtotal, lblNoteSubtotal, Theme.Money(GetSubtotal()));
        UiHelpers.SetCard(lblTotalDue, lblNoteDue, Theme.Money(total));

        lblDiscount.Text = "Discount: " + Theme.Money(GetDiscount());

        decimal change = numPaid.Value - total;
        lblChange.Text = _cart.Count > 0 && change >= 0 ? "Change: " + Theme.Money(change) : "Change: -";

        lblShowing.Text = _cart.Count == 0
            ? "The cart is empty"
            : $"{_cart.Count} medicine(s) in the cart";
    }

    private void cmbDiscount_SelectedIndexChanged(object? sender, EventArgs e)
    {
        bool hasDiscount = cmbDiscount.SelectedIndex != DiscountNone;
        txtHolder.Enabled = hasDiscount;
        txtIdNo.Enabled = hasDiscount;
        if (!hasDiscount)
        {
            txtHolder.Clear();
            txtIdNo.Clear();
        }
        UpdateTotals();
    }

    private void numPaid_ValueChanged(object? sender, EventArgs e) => UpdateTotals();

    // ---------- save ----------

    private void btnComplete_Click(object? sender, EventArgs e)
    {
        lblError.Text = string.Empty;

        if (_cart.Count == 0)
        {
            lblError.Text = "The cart is empty.";
            return;
        }

        string holder = txtHolder.Text.Trim();
        string idNo = txtIdNo.Text.Trim();
        if (cmbDiscount.SelectedIndex != DiscountNone && (holder.Length == 0 || idNo.Length == 0))
        {
            lblError.Text = "Please enter the name and ID number on the senior citizen / PWD ID.";
            return;
        }

        if (numPaid.Value < GetTotal())
        {
            lblError.Text = "The amount paid is less than the total.";
            numPaid.Focus();
            return;
        }

        string discountType = cmbDiscount.SelectedIndex switch
        {
            DiscountSenior => "Senior",
            DiscountPwd => "PWD",
            _ => "None",
        };

        decimal total = GetTotal();
        decimal paid = numPaid.Value;

        string? error = _repo.SaveSale(_cart, discountType, holder, idNo, GetDiscount(), paid, out int saleId);
        if (error != null)
        {
            RefreshPage();
            lblError.Text = error;
            return;
        }

        UiHelpers.Info(FindForm(),
            $"Sale #{saleId} saved.\n\nTotal: {Theme.Money(total)}\nPaid: {Theme.Money(paid)}\nChange: {Theme.Money(paid - total)}");

        _cart.Clear();
        cmbDiscount.SelectedIndex = DiscountNone;
        numPaid.Value = 0;
        RefreshPage();
    }
}