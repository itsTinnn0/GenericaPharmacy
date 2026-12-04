namespace GenericaPharmacy;

partial class FrmStockAdjust
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblHeader = null!;
    private Label lblMedicine = null!;
    private ComboBox cmbMedicine = null!;
    private Label lblCurrent = null!;
    private Label lblMode = null!;
    private ComboBox cmbMode = null!;
    private Label lblDate = null!;
    private DateTimePicker dtpDate = null!;
    private Label lblAmount = null!;
    private NumericUpDown numAmount = null!;
    private Label lblReorder = null!;
    private NumericUpDown numReorder = null!;
    private Label lblPreview = null!;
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
        lblMedicine = new Label();
        cmbMedicine = new ComboBox();
        lblCurrent = new Label();
        lblMode = new Label();
        cmbMode = new ComboBox();
        lblDate = new Label();
        dtpDate = new DateTimePicker();
        lblAmount = new Label();
        numAmount = new NumericUpDown();
        lblReorder = new Label();
        numReorder = new NumericUpDown();
        lblPreview = new Label();
        lblError = new Label();
        btnSave = new Button();
        btnCancel = new Button();
        ((System.ComponentModel.ISupportInitialize)numAmount).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numReorder).BeginInit();
        SuspendLayout();
        // 
        // lblHeader
        // 
        lblHeader.AutoSize = true;
        lblHeader.Font = new Font("Segoe UI Semibold", 15F);
        lblHeader.ForeColor = Color.FromArgb(24, 53, 57);
        lblHeader.Location = new Point(24, 16);
        lblHeader.Size = new Size(300, 28);
        lblHeader.Text = "Stock in";
        lblHeader.Name = "lblHeader";
        lblHeader.TabIndex = 0;
        // 
        // lblMedicine
        // 
        lblMedicine.AutoSize = true;
        lblMedicine.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblMedicine.ForeColor = Color.FromArgb(24, 53, 57);
        lblMedicine.Location = new Point(24, 62);
        lblMedicine.Size = new Size(61, 15);
        lblMedicine.Text = "MEDICINE";
        lblMedicine.Name = "lblMedicine";
        lblMedicine.TabIndex = 1;
        // 
        // cmbMedicine
        // 
        cmbMedicine.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMedicine.FormattingEnabled = true;
        cmbMedicine.Location = new Point(24, 82);
        cmbMedicine.Size = new Size(380, 23);
        cmbMedicine.Name = "cmbMedicine";
        cmbMedicine.TabIndex = 2;
        // 
        // lblCurrent
        // 
        lblCurrent.AutoSize = false;
        lblCurrent.ForeColor = Color.FromArgb(111, 130, 130);
        lblCurrent.Location = new Point(24, 110);
        lblCurrent.Size = new Size(380, 18);
        lblCurrent.Text = "Current quantity: 0";
        lblCurrent.Name = "lblCurrent";
        lblCurrent.TabIndex = 3;
        // 
        // lblMode
        // 
        lblMode.AutoSize = true;
        lblMode.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblMode.ForeColor = Color.FromArgb(24, 53, 57);
        lblMode.Location = new Point(24, 140);
        lblMode.Size = new Size(46, 15);
        lblMode.Text = "ACTION";
        lblMode.Name = "lblMode";
        lblMode.TabIndex = 4;
        // 
        // cmbMode
        // 
        cmbMode.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMode.FormattingEnabled = true;
        cmbMode.Location = new Point(24, 160);
        cmbMode.Size = new Size(380, 23);
        cmbMode.Name = "cmbMode";
        cmbMode.TabIndex = 5;
        // 
        // lblDate
        // 
        lblDate.AutoSize = true;
        lblDate.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblDate.ForeColor = Color.FromArgb(24, 53, 57);
        lblDate.Location = new Point(24, 198);
        lblDate.Size = new Size(52, 15);
        lblDate.Text = "DATE IN";
        lblDate.Name = "lblDate";
        lblDate.TabIndex = 6;
        // 
        // dtpDate
        // 
        dtpDate.Format = DateTimePickerFormat.Short;
        dtpDate.Location = new Point(24, 218);
        dtpDate.Size = new Size(170, 23);
        dtpDate.Name = "dtpDate";
        dtpDate.TabIndex = 7;
        // 
        // lblAmount
        // 
        lblAmount.AutoSize = true;
        lblAmount.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblAmount.ForeColor = Color.FromArgb(24, 53, 57);
        lblAmount.Location = new Point(214, 198);
        lblAmount.Size = new Size(63, 15);
        lblAmount.Text = "QUANTITY";
        lblAmount.Name = "lblAmount";
        lblAmount.TabIndex = 8;
        // 
        // numAmount
        // 
        numAmount.Location = new Point(214, 218);
        numAmount.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        numAmount.Size = new Size(190, 23);
        numAmount.TextAlign = HorizontalAlignment.Right;
        numAmount.Name = "numAmount";
        numAmount.TabIndex = 9;
        // 
        // lblReorder
        // 
        lblReorder.AutoSize = true;
        lblReorder.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblReorder.ForeColor = Color.FromArgb(24, 53, 57);
        lblReorder.Location = new Point(24, 256);
        lblReorder.Size = new Size(88, 15);
        lblReorder.Text = "REORDER LEVEL";
        lblReorder.Name = "lblReorder";
        lblReorder.TabIndex = 10;
        // 
        // numReorder
        // 
        numReorder.Location = new Point(24, 276);
        numReorder.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numReorder.Size = new Size(170, 23);
        numReorder.TextAlign = HorizontalAlignment.Right;
        numReorder.Name = "numReorder";
        numReorder.TabIndex = 11;
        // 
        // lblPreview
        // 
        lblPreview.AutoSize = false;
        lblPreview.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblPreview.ForeColor = Color.FromArgb(19, 125, 105);
        lblPreview.Location = new Point(24, 314);
        lblPreview.Size = new Size(380, 20);
        lblPreview.Text = "New quantity: 0";
        lblPreview.Name = "lblPreview";
        lblPreview.TabIndex = 12;
        // 
        // lblError
        // 
        lblError.AutoSize = false;
        lblError.ForeColor = Color.FromArgb(185, 56, 47);
        lblError.Location = new Point(24, 338);
        lblError.Size = new Size(380, 18);
        lblError.Text = "";
        lblError.Name = "lblError";
        lblError.TabIndex = 13;
        // 
        // btnSave
        // 
        btnSave.BackColor = Color.FromArgb(19, 125, 105);
        btnSave.Cursor = Cursors.Hand;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(222, 372);
        btnSave.Size = new Size(90, 34);
        btnSave.Text = "Save";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Name = "btnSave";
        btnSave.TabIndex = 14;
        btnSave.Click += btnSave_Click;
        // 
        // btnCancel
        // 
        btnCancel.BackColor = Color.White;
        btnCancel.Cursor = Cursors.Hand;
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.FlatAppearance.BorderColor = Color.FromArgb(200, 212, 209);
        btnCancel.FlatAppearance.BorderSize = 1;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.ForeColor = Color.FromArgb(24, 53, 57);
        btnCancel.Location = new Point(320, 372);
        btnCancel.Size = new Size(84, 34);
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = false;
        btnCancel.Name = "btnCancel";
        btnCancel.TabIndex = 15;
        // 
        // FrmStockAdjust
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(428, 434);
        Font = new Font("Segoe UI", 9F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Stock in";
        AcceptButton = btnSave;
        CancelButton = btnCancel;
        Controls.Add(lblHeader);
        Controls.Add(lblMedicine);
        Controls.Add(cmbMedicine);
        Controls.Add(lblCurrent);
        Controls.Add(lblMode);
        Controls.Add(cmbMode);
        Controls.Add(lblDate);
        Controls.Add(dtpDate);
        Controls.Add(lblAmount);
        Controls.Add(numAmount);
        Controls.Add(lblReorder);
        Controls.Add(numReorder);
        Controls.Add(lblPreview);
        Controls.Add(lblError);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        Name = "FrmStockAdjust";
        ((System.ComponentModel.ISupportInitialize)numAmount).EndInit();
        ((System.ComponentModel.ISupportInitialize)numReorder).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}