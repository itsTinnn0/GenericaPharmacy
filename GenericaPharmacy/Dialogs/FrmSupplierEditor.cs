using System.Net.Mail;

namespace GenericaPharmacy;

/// <summary>Add / edit one supplier. Read <see cref="Result"/> after the dialog returns OK.</summary>
public partial class FrmSupplierEditor : Form
{
    private readonly PharmacyRepository _repo = PharmacyRepository.Instance;
    private readonly Supplier _supplier;

    public Supplier? Result { get; private set; }

    public FrmSupplierEditor() : this(null)
    {
    }

    public FrmSupplierEditor(Supplier? existing)
    {
        InitializeComponent();

        bool isNew = existing == null;
        _supplier = existing?.Clone() ?? new Supplier { Id = _repo.NextSupplierId() };

        Text = isNew ? "Add supplier" : "Edit supplier";
        lblHeader.Text = Text;
        btnSave.Text = isNew ? "Add" : "Save";

        txtId.Text = _supplier.Id;
        txtName.Text = _supplier.Name;
        txtContact.Text = _supplier.ContactPerson;
        txtMobile.Text = _supplier.MobileNumber;
        txtLandline.Text = _supplier.LandlineNumber;
        txtEmail.Text = _supplier.Email;
        txtStreet.Text = _supplier.Street;
        txtCity.Text = _supplier.City;
        txtZip.Text = _supplier.ZipCode;
        chkActive.Checked = _supplier.IsActive;
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        string name = txtName.Text.Trim();
        string mobile = txtMobile.Text.Trim();
        string landline = txtLandline.Text.Trim();
        string email = txtEmail.Text.Trim();
        string zip = txtZip.Text.Trim();

        if (name.Length == 0)
        {
            ShowError("Please enter the supplier name.", txtName);
            return;
        }
        if (!IsPhoneNumber(mobile))
        {
            ShowError("The mobile number can only have numbers, spaces, +, - and ( ).", txtMobile);
            return;
        }
        if (!IsPhoneNumber(landline))
        {
            ShowError("The landline number can only have numbers, spaces, +, - and ( ).", txtLandline);
            return;
        }
        if (email.Length > 0 && !MailAddress.TryCreate(email, out _))
        {
            ShowError("That email address does not look right.", txtEmail);
            return;
        }
        if (zip.Length > 0 && !zip.All(char.IsDigit))
        {
            ShowError("The zip code can only have numbers.", txtZip);
            return;
        }

        bool duplicate = _repo.Suppliers.Any(s =>
            !string.Equals(s.Id, _supplier.Id, StringComparison.OrdinalIgnoreCase)
            && string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase));
        if (duplicate)
        {
            ShowError("A supplier with this name already exists.", txtName);
            return;
        }

        _supplier.Name = name;
        _supplier.ContactPerson = txtContact.Text.Trim();
        _supplier.MobileNumber = mobile;
        _supplier.LandlineNumber = landline;
        _supplier.Email = email;
        _supplier.Street = txtStreet.Text.Trim();
        _supplier.City = txtCity.Text.Trim();
        _supplier.ZipCode = zip;
        _supplier.IsActive = chkActive.Checked;

        Result = _supplier;
        DialogResult = DialogResult.OK;
    }

    private static bool IsPhoneNumber(string text) =>
        text.All(c => char.IsDigit(c) || c == ' ' || c == '+' || c == '-' || c == '(' || c == ')');

    private void ShowError(string message, Control focus)
    {
        lblError.Text = message;
        focus.Focus();
    }
}