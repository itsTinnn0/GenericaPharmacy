namespace GenericaPharmacy;

partial class UcSales
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private TableLayoutPanel tlpCards = null!;
    private Panel pnlCardItems = null!;
    private Label lblCaptionItems = null!;
    private Label lblTotalItems = null!;
    private Label lblNoteItems = null!;
    private Panel pnlCardSubtotal = null!;
    private Label lblCaptionSubtotal = null!;
    private Label lblTotalSubtotal = null!;
    private Label lblNoteSubtotal = null!;
    private Panel pnlCardDue = null!;
    private Label lblCaptionDue = null!;
    private Label lblTotalDue = null!;
    private Label lblNoteDue = null!;
    private Panel pnlTable = null!;
    private ComboBox cmbMedicine = null!;
    private NumericUpDown numQty = null!;
    private Button btnAdd = null!;
    private DataGridView dgvCart = null!;
    private Label lblShowing = null!;
    private DataGridViewTextBoxColumn colMedicine = null!;
    private DataGridViewTextBoxColumn colPrice = null!;
    private DataGridViewTextBoxColumn colQty = null!;
    private DataGridViewTextBoxColumn colTotal = null!;
    private DataGridViewButtonColumn colRemove = null!;
    private Panel pnlPayment = null!;
    private Label lblCaptionDiscount = null!;
    private ComboBox cmbDiscount = null!;
    private Label lblCaptionHolder = null!;
    private TextBox txtHolder = null!;
    private Label lblCaptionIdNo = null!;
    private TextBox txtIdNo = null!;
    private Label lblDiscount = null!;
    private Label lblCaptionPaid = null!;
    private NumericUpDown numPaid = null!;
    private Label lblChange = null!;
    private Button btnComplete = null!;
    private Label lblError = null!;
    private Label lblFooter = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
        lblTitle = new Label();
        lblSubtitle = new Label();
        tlpCards = new TableLayoutPanel();
        pnlCardItems = new Panel();
        lblCaptionItems = new Label();
        lblTotalItems = new Label();
        lblNoteItems = new Label();
        pnlCardSubtotal = new Panel();
        lblCaptionSubtotal = new Label();
        lblTotalSubtotal = new Label();
        lblNoteSubtotal = new Label();
        pnlCardDue = new Panel();
        lblCaptionDue = new Label();
        lblTotalDue = new Label();
        lblNoteDue = new Label();
        pnlTable = new Panel();
        cmbMedicine = new ComboBox();
        numQty = new NumericUpDown();
        btnAdd = new Button();
        dgvCart = new DataGridView();
        colMedicine = new DataGridViewTextBoxColumn();
        colPrice = new DataGridViewTextBoxColumn();
        colQty = new DataGridViewTextBoxColumn();
        colTotal = new DataGridViewTextBoxColumn();
        colRemove = new DataGridViewButtonColumn();
        lblShowing = new Label();
        pnlPayment = new Panel();
        lblCaptionDiscount = new Label();
        cmbDiscount = new ComboBox();
        lblCaptionHolder = new Label();
        txtHolder = new TextBox();
        lblCaptionIdNo = new Label();
        txtIdNo = new TextBox();
        lblDiscount = new Label();
        lblCaptionPaid = new Label();
        numPaid = new NumericUpDown();
        lblChange = new Label();
        btnComplete = new Button();
        lblError = new Label();
        lblFooter = new Label();
        tlpCards.SuspendLayout();
        pnlCardItems.SuspendLayout();
        pnlCardSubtotal.SuspendLayout();
        pnlCardDue.SuspendLayout();
        pnlTable.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numQty).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
        pnlPayment.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numPaid).BeginInit();
        SuspendLayout();
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 21F);
        lblTitle.ForeColor = Color.FromArgb(24, 53, 57);
        lblTitle.Location = new Point(32, 24);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(98, 47);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Sales";
        //
        // lblSubtitle
        //
        lblSubtitle.AutoSize = true;
        lblSubtitle.ForeColor = Color.FromArgb(111, 130, 130);
        lblSubtitle.Location = new Point(34, 79);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(296, 20);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Sell medicines and record every sale.";
        //
        // tlpCards
        //
        tlpCards.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        tlpCards.ColumnCount = 3;
        tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
        tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
        tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33334F));
        tlpCards.Controls.Add(pnlCardItems, 0, 0);
        tlpCards.Controls.Add(pnlCardSubtotal, 1, 0);
        tlpCards.Controls.Add(pnlCardDue, 2, 0);
        tlpCards.Location = new Point(32, 121);
        tlpCards.Margin = new Padding(0);
        tlpCards.Name = "tlpCards";
        tlpCards.RowCount = 1;
        tlpCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpCards.Size = new Size(1130, 109);
        tlpCards.TabIndex = 2;
        //
        // pnlCardItems
        //
        pnlCardItems.BackColor = Color.White;
        pnlCardItems.BorderStyle = BorderStyle.FixedSingle;
        pnlCardItems.Controls.Add(lblCaptionItems);
        pnlCardItems.Controls.Add(lblTotalItems);
        pnlCardItems.Controls.Add(lblNoteItems);
        pnlCardItems.Dock = DockStyle.Fill;
        pnlCardItems.Location = new Point(0, 0);
        pnlCardItems.Margin = new Padding(0, 0, 14, 0);
        pnlCardItems.Name = "pnlCardItems";
        pnlCardItems.Size = new Size(362, 109);
        pnlCardItems.TabIndex = 0;
        //
        // lblCaptionItems
        //
        lblCaptionItems.AutoSize = true;
        lblCaptionItems.ForeColor = Color.FromArgb(111, 130, 130);
        lblCaptionItems.Location = new Point(15, 12);
        lblCaptionItems.Name = "lblCaptionItems";
        lblCaptionItems.Size = new Size(94, 20);
        lblCaptionItems.TabIndex = 0;
        lblCaptionItems.Text = "Items in cart";
        //
        // lblTotalItems
        //
        lblTotalItems.AutoSize = true;
        lblTotalItems.Font = new Font("Segoe UI Semibold", 19F);
        lblTotalItems.ForeColor = Color.FromArgb(24, 53, 57);
        lblTotalItems.Location = new Point(14, 36);
        lblTotalItems.Name = "lblTotalItems";
        lblTotalItems.Size = new Size(38, 45);
        lblTotalItems.TabIndex = 1;
        lblTotalItems.Text = "0";
        //
        // lblNoteItems
        //
        lblNoteItems.AutoSize = true;
        lblNoteItems.ForeColor = Color.FromArgb(111, 130, 130);
        lblNoteItems.Location = new Point(64, 56);
        lblNoteItems.Name = "lblNoteItems";
        lblNoteItems.Size = new Size(116, 20);
        lblNoteItems.TabIndex = 2;
        lblNoteItems.Text = "Pieces to be sold";
        //
        // pnlCardSubtotal
        //
        pnlCardSubtotal.BackColor = Color.White;
        pnlCardSubtotal.BorderStyle = BorderStyle.FixedSingle;
        pnlCardSubtotal.Controls.Add(lblCaptionSubtotal);
        pnlCardSubtotal.Controls.Add(lblTotalSubtotal);
        pnlCardSubtotal.Controls.Add(lblNoteSubtotal);
        pnlCardSubtotal.Dock = DockStyle.Fill;
        pnlCardSubtotal.Location = new Point(376, 0);
        pnlCardSubtotal.Margin = new Padding(0, 0, 14, 0);
        pnlCardSubtotal.Name = "pnlCardSubtotal";
        pnlCardSubtotal.Size = new Size(362, 109);
        pnlCardSubtotal.TabIndex = 1;
        //
        // lblCaptionSubtotal
        //
        lblCaptionSubtotal.AutoSize = true;
        lblCaptionSubtotal.ForeColor = Color.FromArgb(111, 130, 130);
        lblCaptionSubtotal.Location = new Point(15, 12);
        lblCaptionSubtotal.Name = "lblCaptionSubtotal";
        lblCaptionSubtotal.Size = new Size(65, 20);
        lblCaptionSubtotal.TabIndex = 0;
        lblCaptionSubtotal.Text = "Subtotal";
        //
        // lblTotalSubtotal
        //
        lblTotalSubtotal.AutoSize = true;
        lblTotalSubtotal.Font = new Font("Segoe UI Semibold", 19F);
        lblTotalSubtotal.ForeColor = Color.FromArgb(24, 53, 57);
        lblTotalSubtotal.Location = new Point(14, 36);
        lblTotalSubtotal.Name = "lblTotalSubtotal";
        lblTotalSubtotal.Size = new Size(38, 45);
        lblTotalSubtotal.TabIndex = 1;
        lblTotalSubtotal.Text = "0";
        //
        // lblNoteSubtotal
        //
        lblNoteSubtotal.AutoSize = true;
        lblNoteSubtotal.ForeColor = Color.FromArgb(111, 130, 130);
        lblNoteSubtotal.Location = new Point(64, 56);
        lblNoteSubtotal.Name = "lblNoteSubtotal";
        lblNoteSubtotal.Size = new Size(116, 20);
        lblNoteSubtotal.TabIndex = 2;
        lblNoteSubtotal.Text = "Before discount";
        //
        // pnlCardDue
        //
        pnlCardDue.BackColor = Color.White;
        pnlCardDue.BorderStyle = BorderStyle.FixedSingle;
        pnlCardDue.Controls.Add(lblCaptionDue);
        pnlCardDue.Controls.Add(lblTotalDue);
        pnlCardDue.Controls.Add(lblNoteDue);
        pnlCardDue.Dock = DockStyle.Fill;
        pnlCardDue.Location = new Point(752, 0);
        pnlCardDue.Margin = new Padding(0);
        pnlCardDue.Name = "pnlCardDue";
        pnlCardDue.Size = new Size(378, 109);
        pnlCardDue.TabIndex = 2;
        //
        // lblCaptionDue
        //
        lblCaptionDue.AutoSize = true;
        lblCaptionDue.ForeColor = Color.FromArgb(111, 130, 130);
        lblCaptionDue.Location = new Point(15, 12);
        lblCaptionDue.Name = "lblCaptionDue";
        lblCaptionDue.Size = new Size(70, 20);
        lblCaptionDue.TabIndex = 0;
        lblCaptionDue.Text = "Total due";
        //
        // lblTotalDue
        //
        lblTotalDue.AutoSize = true;
        lblTotalDue.Font = new Font("Segoe UI Semibold", 19F);
        lblTotalDue.ForeColor = Color.FromArgb(24, 53, 57);
        lblTotalDue.Location = new Point(14, 36);
        lblTotalDue.Name = "lblTotalDue";
        lblTotalDue.Size = new Size(38, 45);
        lblTotalDue.TabIndex = 1;
        lblTotalDue.Text = "0";
        //
        // lblNoteDue
        //
        lblNoteDue.AutoSize = true;
        lblNoteDue.ForeColor = Color.FromArgb(111, 130, 130);
        lblNoteDue.Location = new Point(64, 56);
        lblNoteDue.Name = "lblNoteDue";
        lblNoteDue.Size = new Size(116, 20);
        lblNoteDue.TabIndex = 2;
        lblNoteDue.Text = "After discount";
        //
        // pnlTable
        //
        pnlTable.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlTable.BackColor = Color.White;
        pnlTable.BorderStyle = BorderStyle.FixedSingle;
        pnlTable.Controls.Add(cmbMedicine);
        pnlTable.Controls.Add(numQty);
        pnlTable.Controls.Add(btnAdd);
        pnlTable.Controls.Add(dgvCart);
        pnlTable.Controls.Add(lblShowing);
        pnlTable.Location = new Point(32, 251);
        pnlTable.Margin = new Padding(3, 4, 3, 4);
        pnlTable.Name = "pnlTable";
        pnlTable.Padding = new Padding(16, 19, 16, 19);
        pnlTable.Size = new Size(740, 602);
        pnlTable.TabIndex = 3;
        //
        // cmbMedicine
        //
        cmbMedicine.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cmbMedicine.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMedicine.FormattingEnabled = true;
        cmbMedicine.Location = new Point(22, 32);
        cmbMedicine.Margin = new Padding(3, 4, 3, 4);
        cmbMedicine.Name = "cmbMedicine";
        cmbMedicine.Size = new Size(440, 28);
        cmbMedicine.TabIndex = 0;
        //
        // numQty
        //
        numQty.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        numQty.BorderStyle = BorderStyle.FixedSingle;
        numQty.Location = new Point(470, 33);
        numQty.Margin = new Padding(3, 4, 3, 4);
        numQty.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        numQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numQty.Name = "numQty";
        numQty.Size = new Size(80, 27);
        numQty.TabIndex = 1;
        numQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
        //
        // btnAdd
        //
        btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAdd.BackColor = Color.FromArgb(19, 125, 105);
        btnAdd.Cursor = Cursors.Hand;
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(558, 28);
        btnAdd.Margin = new Padding(3, 4, 3, 4);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(160, 36);
        btnAdd.TabIndex = 2;
        btnAdd.Text = "＋  Add to cart";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += btnAdd_Click;
        //
        // dgvCart
        //
        dgvCart.AllowUserToAddRows = false;
        dgvCart.AllowUserToDeleteRows = false;
        dgvCart.AllowUserToResizeRows = false;
        dgvCart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvCart.BackgroundColor = Color.White;
        dgvCart.BorderStyle = BorderStyle.None;
        dgvCart.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvCart.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 249);
        dataGridViewCellStyle1.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        dataGridViewCellStyle1.ForeColor = Color.FromArgb(111, 130, 130);
        dataGridViewCellStyle1.Padding = new Padding(6, 0, 6, 0);
        dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(248, 250, 249);
        dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(111, 130, 130);
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
        dgvCart.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        dgvCart.ColumnHeadersHeight = 38;
        dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvCart.Columns.AddRange(new DataGridViewColumn[] { colMedicine, colPrice, colQty, colTotal, colRemove });
        dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle6.BackColor = SystemColors.Window;
        dataGridViewCellStyle6.Font = new Font("Segoe UI", 8.5F);
        dataGridViewCellStyle6.ForeColor = Color.FromArgb(24, 53, 57);
        dataGridViewCellStyle6.Padding = new Padding(6, 0, 6, 0);
        dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(231, 245, 240);
        dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(24, 53, 57);
        dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
        dgvCart.DefaultCellStyle = dataGridViewCellStyle6;
        dgvCart.EnableHeadersVisualStyles = false;
        dgvCart.GridColor = Color.FromArgb(232, 238, 236);
        dgvCart.Location = new Point(17, 76);
        dgvCart.Margin = new Padding(3, 4, 3, 4);
        dgvCart.MultiSelect = false;
        dgvCart.Name = "dgvCart";
        dgvCart.ReadOnly = true;
        dgvCart.RowHeadersVisible = false;
        dgvCart.RowHeadersWidth = 51;
        dgvCart.RowTemplate.Height = 36;
        dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCart.Size = new Size(704, 481);
        dgvCart.TabIndex = 3;
        dgvCart.CellContentClick += dgvCart_CellContentClick;
        //
        // colMedicine
        //
        colMedicine.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colMedicine.FillWeight = 160F;
        colMedicine.HeaderText = "MEDICINE";
        colMedicine.MinimumWidth = 6;
        colMedicine.Name = "colMedicine";
        colMedicine.ReadOnly = true;
        colMedicine.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colPrice
        //
        colPrice.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle2.Padding = new Padding(6, 0, 14, 0);
        colPrice.DefaultCellStyle = dataGridViewCellStyle2;
        colPrice.FillWeight = 70F;
        colPrice.HeaderText = "PRICE";
        colPrice.MinimumWidth = 6;
        colPrice.Name = "colPrice";
        colPrice.ReadOnly = true;
        colPrice.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colQty
        //
        colQty.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle3.Padding = new Padding(6, 0, 14, 0);
        colQty.DefaultCellStyle = dataGridViewCellStyle3;
        colQty.FillWeight = 50F;
        colQty.HeaderText = "QTY";
        colQty.MinimumWidth = 6;
        colQty.Name = "colQty";
        colQty.ReadOnly = true;
        colQty.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colTotal
        //
        colTotal.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle4.Padding = new Padding(6, 0, 14, 0);
        colTotal.DefaultCellStyle = dataGridViewCellStyle4;
        colTotal.FillWeight = 70F;
        colTotal.HeaderText = "TOTAL";
        colTotal.MinimumWidth = 6;
        colTotal.Name = "colTotal";
        colTotal.ReadOnly = true;
        colTotal.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colRemove
        //
        colRemove.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dataGridViewCellStyle5.BackColor = Color.White;
        dataGridViewCellStyle5.ForeColor = Color.FromArgb(192, 57, 43);
        dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(231, 245, 240);
        dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(192, 57, 43);
        colRemove.DefaultCellStyle = dataGridViewCellStyle5;
        colRemove.FlatStyle = FlatStyle.Flat;
        colRemove.HeaderText = "";
        colRemove.MinimumWidth = 6;
        colRemove.Name = "colRemove";
        colRemove.ReadOnly = true;
        colRemove.Resizable = DataGridViewTriState.False;
        colRemove.Text = "Remove";
        colRemove.UseColumnTextForButtonValue = true;
        colRemove.Width = 80;
        //
        // lblShowing
        //
        lblShowing.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblShowing.AutoSize = true;
        lblShowing.ForeColor = Color.FromArgb(111, 130, 130);
        lblShowing.Location = new Point(17, 568);
        lblShowing.Name = "lblShowing";
        lblShowing.Size = new Size(122, 20);
        lblShowing.TabIndex = 4;
        lblShowing.Text = "The cart is empty";
        //
        // pnlPayment
        //
        pnlPayment.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
        pnlPayment.BackColor = Color.White;
        pnlPayment.BorderStyle = BorderStyle.FixedSingle;
        pnlPayment.Controls.Add(lblCaptionDiscount);
        pnlPayment.Controls.Add(cmbDiscount);
        pnlPayment.Controls.Add(lblCaptionHolder);
        pnlPayment.Controls.Add(txtHolder);
        pnlPayment.Controls.Add(lblCaptionIdNo);
        pnlPayment.Controls.Add(txtIdNo);
        pnlPayment.Controls.Add(lblDiscount);
        pnlPayment.Controls.Add(lblCaptionPaid);
        pnlPayment.Controls.Add(numPaid);
        pnlPayment.Controls.Add(lblChange);
        pnlPayment.Controls.Add(btnComplete);
        pnlPayment.Controls.Add(lblError);
        pnlPayment.Location = new Point(790, 251);
        pnlPayment.Margin = new Padding(3, 4, 3, 4);
        pnlPayment.Name = "pnlPayment";
        pnlPayment.Size = new Size(372, 602);
        pnlPayment.TabIndex = 4;
        //
        // lblCaptionDiscount
        //
        lblCaptionDiscount.AutoSize = true;
        lblCaptionDiscount.ForeColor = Color.FromArgb(111, 130, 130);
        lblCaptionDiscount.Location = new Point(20, 20);
        lblCaptionDiscount.Name = "lblCaptionDiscount";
        lblCaptionDiscount.Size = new Size(67, 20);
        lblCaptionDiscount.TabIndex = 0;
        lblCaptionDiscount.Text = "Discount";
        //
        // cmbDiscount
        //
        cmbDiscount.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDiscount.FormattingEnabled = true;
        cmbDiscount.Location = new Point(20, 44);
        cmbDiscount.Margin = new Padding(3, 4, 3, 4);
        cmbDiscount.Name = "cmbDiscount";
        cmbDiscount.Size = new Size(330, 28);
        cmbDiscount.TabIndex = 1;
        cmbDiscount.SelectedIndexChanged += cmbDiscount_SelectedIndexChanged;
        //
        // lblCaptionHolder
        //
        lblCaptionHolder.AutoSize = true;
        lblCaptionHolder.ForeColor = Color.FromArgb(111, 130, 130);
        lblCaptionHolder.Location = new Point(20, 86);
        lblCaptionHolder.Name = "lblCaptionHolder";
        lblCaptionHolder.Size = new Size(112, 20);
        lblCaptionHolder.TabIndex = 2;
        lblCaptionHolder.Text = "Name on the ID";
        //
        // txtHolder
        //
        txtHolder.BorderStyle = BorderStyle.FixedSingle;
        txtHolder.Location = new Point(20, 110);
        txtHolder.Margin = new Padding(3, 4, 3, 4);
        txtHolder.Name = "txtHolder";
        txtHolder.Size = new Size(330, 27);
        txtHolder.TabIndex = 3;
        //
        // lblCaptionIdNo
        //
        lblCaptionIdNo.AutoSize = true;
        lblCaptionIdNo.ForeColor = Color.FromArgb(111, 130, 130);
        lblCaptionIdNo.Location = new Point(20, 152);
        lblCaptionIdNo.Name = "lblCaptionIdNo";
        lblCaptionIdNo.Size = new Size(170, 20);
        lblCaptionIdNo.TabIndex = 4;
        lblCaptionIdNo.Text = "Senior / PWD ID number";
        //
        // txtIdNo
        //
        txtIdNo.BorderStyle = BorderStyle.FixedSingle;
        txtIdNo.Location = new Point(20, 176);
        txtIdNo.Margin = new Padding(3, 4, 3, 4);
        txtIdNo.Name = "txtIdNo";
        txtIdNo.Size = new Size(330, 27);
        txtIdNo.TabIndex = 5;
        //
        // lblDiscount
        //
        lblDiscount.ForeColor = Color.FromArgb(24, 53, 57);
        lblDiscount.Location = new Point(20, 222);
        lblDiscount.Name = "lblDiscount";
        lblDiscount.Size = new Size(330, 25);
        lblDiscount.TabIndex = 6;
        lblDiscount.Text = "Discount: -";
        //
        // lblCaptionPaid
        //
        lblCaptionPaid.AutoSize = true;
        lblCaptionPaid.ForeColor = Color.FromArgb(111, 130, 130);
        lblCaptionPaid.Location = new Point(20, 264);
        lblCaptionPaid.Name = "lblCaptionPaid";
        lblCaptionPaid.Size = new Size(92, 20);
        lblCaptionPaid.TabIndex = 7;
        lblCaptionPaid.Text = "Amount paid";
        //
        // numPaid
        //
        numPaid.BorderStyle = BorderStyle.FixedSingle;
        numPaid.DecimalPlaces = 2;
        numPaid.Location = new Point(20, 288);
        numPaid.Margin = new Padding(3, 4, 3, 4);
        numPaid.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        numPaid.Name = "numPaid";
        numPaid.Size = new Size(330, 27);
        numPaid.TabIndex = 8;
        numPaid.ThousandsSeparator = true;
        numPaid.ValueChanged += numPaid_ValueChanged;
        //
        // lblChange
        //
        lblChange.Font = new Font("Segoe UI Semibold", 16F);
        lblChange.ForeColor = Color.FromArgb(24, 53, 57);
        lblChange.Location = new Point(20, 330);
        lblChange.Name = "lblChange";
        lblChange.Size = new Size(330, 37);
        lblChange.TabIndex = 9;
        lblChange.Text = "Change: -";
        //
        // btnComplete
        //
        btnComplete.BackColor = Color.FromArgb(19, 125, 105);
        btnComplete.Cursor = Cursors.Hand;
        btnComplete.FlatAppearance.BorderSize = 0;
        btnComplete.FlatStyle = FlatStyle.Flat;
        btnComplete.ForeColor = Color.White;
        btnComplete.Location = new Point(20, 384);
        btnComplete.Margin = new Padding(3, 4, 3, 4);
        btnComplete.Name = "btnComplete";
        btnComplete.Size = new Size(330, 51);
        btnComplete.TabIndex = 10;
        btnComplete.Text = "✓  Complete sale";
        btnComplete.UseVisualStyleBackColor = false;
        btnComplete.Click += btnComplete_Click;
        //
        // lblError
        //
        lblError.ForeColor = Color.FromArgb(192, 57, 43);
        lblError.Location = new Point(20, 447);
        lblError.Name = "lblError";
        lblError.Size = new Size(330, 80);
        lblError.TabIndex = 11;
        //
        // lblFooter
        //
        lblFooter.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblFooter.AutoSize = true;
        lblFooter.ForeColor = Color.FromArgb(111, 130, 130);
        lblFooter.Location = new Point(33, 867);
        lblFooter.Name = "lblFooter";
        lblFooter.Size = new Size(520, 20);
        lblFooter.TabIndex = 5;
        lblFooter.Text = "Senior citizen and PWD discounts need the name and ID number on the card.";
        //
        // UcSales
        //
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 248, 247);
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(tlpCards);
        Controls.Add(pnlTable);
        Controls.Add(pnlPayment);
        Controls.Add(lblFooter);
        Font = new Font("Segoe UI", 9F);
        Margin = new Padding(3, 4, 3, 4);
        Name = "UcSales";
        Size = new Size(1194, 919);
        tlpCards.ResumeLayout(false);
        pnlCardItems.ResumeLayout(false);
        pnlCardItems.PerformLayout();
        pnlCardSubtotal.ResumeLayout(false);
        pnlCardSubtotal.PerformLayout();
        pnlCardDue.ResumeLayout(false);
        pnlCardDue.PerformLayout();
        pnlTable.ResumeLayout(false);
        pnlTable.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numQty).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
        pnlPayment.ResumeLayout(false);
        pnlPayment.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numPaid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}