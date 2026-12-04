namespace GenericaPharmacy;

partial class FrmSupplierEditor
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblHeader = null!;
    private Label lblId = null!;
    private TextBox txtId = null!;
    private CheckBox chkActive = null!;
    private Label lblName = null!;
    private TextBox txtName = null!;
    private Label lblContact = null!;
    private TextBox txtContact = null!;
    private Label lblMobile = null!;
    private TextBox txtMobile = null!;
    private Label lblLandline = null!;
    private TextBox txtLandline = null!;
    private Label lblEmail = null!;
    private TextBox txtEmail = null!;
    private Label lblStreet = null!;
    private TextBox txtStreet = null!;
    private Label lblCity = null!;
    private TextBox txtCity = null!;
    private Label lblZip = null!;
    private TextBox txtZip = null!;
    private Label lblError = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblHeader = new Label();
        lblId = new Label();
        txtId = new TextBox();
        chkActive = new CheckBox();
        lblName = new Label();
        txtName = new TextBox();
        lblContact = new Label();
        txtContact = new TextBox();
        lblMobile = new Label();
        txtMobile = new TextBox();
        lblLandline = new Label();
        txtLandline = new TextBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblStreet = new Label();
        txtStreet = new TextBox();
        lblCity = new Label();
        txtCity = new TextBox();
        lblZip = new Label();
        txtZip = new TextBox();
        lblError = new Label();
        btnSave = new Button();
        btnCancel = new Button();
        SuspendLayout();
        // 
        // lblHeader
        // 
        lblHeader.AutoSize = true;
        lblHeader.Font = new Font("Segoe UI Semibold", 15F);
        lblHeader.ForeColor = Color.FromArgb(24, 53, 57);
        lblHeader.Location = new Point(24, 16);
        lblHeader.Name = "lblHeader";
        lblHeader.Size = new Size(128, 28);
        lblHeader.TabIndex = 0;
        lblHeader.Text = "Add supplier";
        // 
        // lblId
        // 
        lblId.AutoSize = true;
        lblId.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblId.ForeColor = Color.FromArgb(24, 53, 57);
        lblId.Location = new Point(24, 62);
        lblId.Name = "lblId";
        lblId.Size = new Size(77, 15);
        lblId.TabIndex = 1;
        lblId.Text = "SUPPLIER ID";
        // 
        // txtId
        // 
        txtId.BackColor = Color.FromArgb(245, 248, 247);
        txtId.BorderStyle = BorderStyle.FixedSingle;
        txtId.Location = new Point(24, 82);
        txtId.Name = "txtId";
        txtId.ReadOnly = true;
        txtId.Size = new Size(170, 23);
        txtId.TabIndex = 2;
        txtId.TabStop = false;
        // 
        // chkActive
        // 
        chkActive.AutoSize = true;
        chkActive.Checked = true;
        chkActive.CheckState = CheckState.Checked;
        chkActive.Cursor = Cursors.Hand;
        chkActive.ForeColor = Color.FromArgb(24, 53, 57);
        chkActive.Location = new Point(214, 84);
        chkActive.Name = "chkActive";
        chkActive.Size = new Size(104, 19);
        chkActive.TabIndex = 3;
        chkActive.Text = "Active supplier";
        chkActive.UseVisualStyleBackColor = true;
        // 
        // lblName
        // 
        lblName.AutoSize = true;
        lblName.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblName.ForeColor = Color.FromArgb(24, 53, 57);
        lblName.Location = new Point(24, 120);
        lblName.Name = "lblName";
        lblName.Size = new Size(105, 15);
        lblName.TabIndex = 4;
        lblName.Text = "SUPPLIER NAME *";
        // 
        // txtName
        // 
        txtName.BorderStyle = BorderStyle.FixedSingle;
        txtName.Location = new Point(24, 140);
        txtName.MaxLength = 150;
        txtName.Name = "txtName";
        txtName.Size = new Size(380, 23);
        txtName.TabIndex = 5;
        // 
        // lblContact
        // 
        lblContact.AutoSize = true;
        lblContact.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblContact.ForeColor = Color.FromArgb(24, 53, 57);
        lblContact.Location = new Point(24, 178);
        lblContact.Name = "lblContact";
        lblContact.Size = new Size(98, 15);
        lblContact.TabIndex = 6;
        lblContact.Text = "CONTACT PERSON";
        // 
        // txtContact
        // 
        txtContact.BorderStyle = BorderStyle.FixedSingle;
        txtContact.Location = new Point(24, 198);
        txtContact.MaxLength = 150;
        txtContact.Name = "txtContact";
        txtContact.Size = new Size(380, 23);
        txtContact.TabIndex = 7;
        // 
        // lblMobile
        // 
        lblMobile.AutoSize = true;
        lblMobile.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblMobile.ForeColor = Color.FromArgb(24, 53, 57);
        lblMobile.Location = new Point(24, 236);
        lblMobile.Name = "lblMobile";
        lblMobile.Size = new Size(91, 15);
        lblMobile.TabIndex = 8;
        lblMobile.Text = "MOBILE NUMBER";
        // 
        // txtMobile
        // 
        txtMobile.BorderStyle = BorderStyle.FixedSingle;
        txtMobile.Location = new Point(24, 256);
        txtMobile.MaxLength = 20;
        txtMobile.Name = "txtMobile";
        txtMobile.Size = new Size(182, 23);
        txtMobile.TabIndex = 9;
        // 
        // lblLandline
        // 
        lblLandline.AutoSize = true;
        lblLandline.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblLandline.ForeColor = Color.FromArgb(24, 53, 57);
        lblLandline.Location = new Point(222, 236);
        lblLandline.Name = "lblLandline";
        lblLandline.Size = new Size(105, 15);
        lblLandline.TabIndex = 10;
        lblLandline.Text = "LANDLINE NUMBER";
        // 
        // txtLandline
        // 
        txtLandline.BorderStyle = BorderStyle.FixedSingle;
        txtLandline.Location = new Point(222, 256);
        txtLandline.MaxLength = 20;
        txtLandline.Name = "txtLandline";
        txtLandline.Size = new Size(182, 23);
        txtLandline.TabIndex = 11;
        // 
        // lblEmail
        // 
        lblEmail.AutoSize = true;
        lblEmail.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblEmail.ForeColor = Color.FromArgb(24, 53, 57);
        lblEmail.Location = new Point(24, 294);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(35, 15);
        lblEmail.TabIndex = 12;
        lblEmail.Text = "EMAIL";
        // 
        // txtEmail
        // 
        txtEmail.BorderStyle = BorderStyle.FixedSingle;
        txtEmail.Location = new Point(24, 314);
        txtEmail.MaxLength = 150;
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(380, 23);
        txtEmail.TabIndex = 13;
        // 
        // lblStreet
        // 
        lblStreet.AutoSize = true;
        lblStreet.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblStreet.ForeColor = Color.FromArgb(24, 53, 57);
        lblStreet.Location = new Point(24, 352);
        lblStreet.Name = "lblStreet";
        lblStreet.Size = new Size(42, 15);
        lblStreet.TabIndex = 14;
        lblStreet.Text = "STREET";
        // 
        // txtStreet
        // 
        txtStreet.BorderStyle = BorderStyle.FixedSingle;
        txtStreet.Location = new Point(24, 372);
        txtStreet.MaxLength = 200;
        txtStreet.Name = "txtStreet";
        txtStreet.Size = new Size(380, 23);
        txtStreet.TabIndex = 15;
        // 
        // lblCity
        // 
        lblCity.AutoSize = true;
        lblCity.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblCity.ForeColor = Color.FromArgb(24, 53, 57);
        lblCity.Location = new Point(24, 410);
        lblCity.Name = "lblCity";
        lblCity.Size = new Size(133, 15);
        lblCity.TabIndex = 16;
        lblCity.Text = "MUNICIPALITY / CITY";
        // 
        // txtCity
        // 
        txtCity.BorderStyle = BorderStyle.FixedSingle;
        txtCity.Location = new Point(24, 430);
        txtCity.MaxLength = 100;
        txtCity.Name = "txtCity";
        txtCity.Size = new Size(270, 23);
        txtCity.TabIndex = 17;
        // 
        // lblZip
        // 
        lblZip.AutoSize = true;
        lblZip.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblZip.ForeColor = Color.FromArgb(24, 53, 57);
        lblZip.Location = new Point(304, 410);
        lblZip.Name = "lblZip";
        lblZip.Size = new Size(56, 15);
        lblZip.TabIndex = 18;
        lblZip.Text = "ZIP CODE";
        // 
        // txtZip
        // 
        txtZip.BorderStyle = BorderStyle.FixedSingle;
        txtZip.Location = new Point(304, 430);
        txtZip.MaxLength = 10;
        txtZip.Name = "txtZip";
        txtZip.Size = new Size(100, 23);
        txtZip.TabIndex = 19;
        // 
        // lblError
        // 
        lblError.ForeColor = Color.FromArgb(185, 56, 47);
        lblError.Location = new Point(24, 466);
        lblError.Name = "lblError";
        lblError.Size = new Size(380, 18);
        lblError.TabIndex = 20;
        // 
        // btnSave
        // 
        btnSave.BackColor = Color.FromArgb(19, 125, 105);
        btnSave.Cursor = Cursors.Hand;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(222, 498);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(90, 34);
        btnSave.TabIndex = 21;
        btnSave.Text = "Save";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += btnSave_Click;
        // 
        // btnCancel
        // 
        btnCancel.BackColor = Color.White;
        btnCancel.Cursor = Cursors.Hand;
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.FlatAppearance.BorderColor = Color.FromArgb(200, 212, 209);
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.ForeColor = Color.FromArgb(24, 53, 57);
        btnCancel.Location = new Point(320, 498);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(84, 34);
        btnCancel.TabIndex = 22;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = false;
        // 
        // FrmSupplierEditor
        // 
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        CancelButton = btnCancel;
        ClientSize = new Size(428, 556);
        Controls.Add(lblHeader);
        Controls.Add(lblId);
        Controls.Add(txtId);
        Controls.Add(chkActive);
        Controls.Add(lblName);
        Controls.Add(txtName);
        Controls.Add(lblContact);
        Controls.Add(txtContact);
        Controls.Add(lblMobile);
        Controls.Add(txtMobile);
        Controls.Add(lblLandline);
        Controls.Add(txtLandline);
        Controls.Add(lblEmail);
        Controls.Add(txtEmail);
        Controls.Add(lblStreet);
        Controls.Add(txtStreet);
        Controls.Add(lblCity);
        Controls.Add(txtCity);
        Controls.Add(lblZip);
        Controls.Add(txtZip);
        Controls.Add(lblError);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        Font = new Font("Segoe UI", 9F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FrmSupplierEditor";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Supplier";
        ResumeLayout(false);
        PerformLayout();
    }
}