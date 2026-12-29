namespace BilOO_POS
{
    partial class FrmProduct
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            TlpMain = new TableLayoutPanel();
            panel1 = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            LblProductName = new Label();
            LblProductTName = new Label();
            LblProductAlternateName = new Label();
            TxtProductName = new TextBox();
            TxtProductTamilName = new TextBox();
            TxtProductAlternateName = new TextBox();
            tableLayoutPanel2 = new TableLayoutPanel();
            BtnSave = new Button();
            BtnCancel = new Button();
            TxtBarcode = new TextBox();
            label1 = new Label();
            TxtBarcodeGrid = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            deleteColumn = new DataGridViewButtonColumn();
            CmbCategoryType = new ComboBox();
            LblQtyType = new Label();
            CmbQtyType = new ComboBox();
            LblCategoryType = new Label();
            label3 = new Label();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            label4 = new Label();
            textBox1 = new TextBox();
            label5 = new Label();
            LblMaintainStock = new Label();
            CmbMaintainStock = new ComboBox();
            LblCBORateMaster = new Label();
            CmbCBORateMaster = new ComboBox();
            label2 = new Label();
            CmbAllowRateChange = new ComboBox();
            label9 = new Label();
            CmbActive = new ComboBox();
            panel2 = new Panel();
            tableLayoutPanel3 = new TableLayoutPanel();
            DGView = new DataGridView();
            tableLayoutPanel4 = new TableLayoutPanel();
            BtnExit = new Button();
            BtnEdit = new Button();
            BtnDelete = new Button();
            LblHelp = new Label();
            PanelFilter = new Panel();
            tableLayoutPanel5 = new TableLayoutPanel();
            LblFilterCatType = new Label();
            CmbFilterCategoryType = new ComboBox();
            CmbFilterQtyType = new ComboBox();
            LblFilterActive = new Label();
            CmbFilterActive = new ComboBox();
            LblFilterProduct = new Label();
            TxtFilterProduct = new TextBox();
            LblFilters = new Label();
            LblFilterQtyType = new Label();
            label10 = new Label();
            CmbFilterMaintainStock = new ComboBox();
            ErrorProvider = new ErrorProvider(components);
            TlpMain.SuspendLayout();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)TxtBarcodeGrid).BeginInit();
            panel2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DGView).BeginInit();
            tableLayoutPanel4.SuspendLayout();
            PanelFilter.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ErrorProvider).BeginInit();
            SuspendLayout();
            // 
            // TlpMain
            // 
            TlpMain.ColumnCount = 4;
            TlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 0.993365765F));
            TlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34.36868F));
            TlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 63.643528F));
            TlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 0.9944301F));
            TlpMain.Controls.Add(panel1, 1, 2);
            TlpMain.Controls.Add(panel2, 2, 1);
            TlpMain.Dock = DockStyle.Fill;
            TlpMain.Location = new Point(0, 0);
            TlpMain.Name = "TlpMain";
            TlpMain.RowCount = 5;
            TlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 2.88461542F));
            TlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 1.453958F));
            TlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 90.95315F));
            TlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 1.77705979F));
            TlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 2.88461542F));
            TlpMain.Size = new Size(1379, 814);
            TlpMain.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(tableLayoutPanel1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(16, 37);
            panel1.Name = "panel1";
            panel1.Size = new Size(467, 734);
            panel1.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 0.9835724F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40.1297531F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55.8970032F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 2.989667F));
            tableLayoutPanel1.Controls.Add(LblProductName, 1, 1);
            tableLayoutPanel1.Controls.Add(LblProductTName, 1, 2);
            tableLayoutPanel1.Controls.Add(LblProductAlternateName, 1, 3);
            tableLayoutPanel1.Controls.Add(TxtProductName, 2, 1);
            tableLayoutPanel1.Controls.Add(TxtProductTamilName, 2, 2);
            tableLayoutPanel1.Controls.Add(TxtProductAlternateName, 2, 3);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 2, 17);
            tableLayoutPanel1.Controls.Add(TxtBarcode, 2, 4);
            tableLayoutPanel1.Controls.Add(label1, 1, 4);
            tableLayoutPanel1.Controls.Add(TxtBarcodeGrid, 2, 5);
            tableLayoutPanel1.Controls.Add(CmbCategoryType, 2, 9);
            tableLayoutPanel1.Controls.Add(LblQtyType, 1, 10);
            tableLayoutPanel1.Controls.Add(CmbQtyType, 2, 10);
            tableLayoutPanel1.Controls.Add(LblCategoryType, 1, 9);
            tableLayoutPanel1.Controls.Add(label3, 1, 8);
            tableLayoutPanel1.Controls.Add(comboBox1, 2, 8);
            tableLayoutPanel1.Controls.Add(comboBox2, 2, 11);
            tableLayoutPanel1.Controls.Add(label4, 1, 11);
            tableLayoutPanel1.Controls.Add(textBox1, 2, 12);
            tableLayoutPanel1.Controls.Add(label5, 1, 12);
            tableLayoutPanel1.Controls.Add(LblMaintainStock, 1, 13);
            tableLayoutPanel1.Controls.Add(CmbMaintainStock, 2, 13);
            tableLayoutPanel1.Controls.Add(LblCBORateMaster, 1, 14);
            tableLayoutPanel1.Controls.Add(CmbCBORateMaster, 2, 14);
            tableLayoutPanel1.Controls.Add(label2, 1, 15);
            tableLayoutPanel1.Controls.Add(CmbAllowRateChange, 2, 15);
            tableLayoutPanel1.Controls.Add(label9, 1, 16);
            tableLayoutPanel1.Controls.Add(CmbActive, 2, 16);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point);
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 19;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 0.00236129318F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 5.88207531F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 5.88207531F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 5.88207531F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 5.88207531F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 5.88207531F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 5.88207531F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 5.88207531F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 5.88207531F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 5.88207531F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 5.88207531F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 5.88207531F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 5.88207531F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 5.88207531F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 5.88207531F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 5.88207531F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 5.88207531F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 5.88207531F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 0.00236129342F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(465, 732);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // LblProductName
            // 
            LblProductName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            LblProductName.AutoSize = true;
            LblProductName.ForeColor = Color.FromArgb(163, 0, 34);
            LblProductName.Location = new Point(7, 12);
            LblProductName.Name = "LblProductName";
            LblProductName.Size = new Size(180, 19);
            LblProductName.TabIndex = 0;
            LblProductName.Text = "Product Name";
            // 
            // LblProductTName
            // 
            LblProductTName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            LblProductTName.AutoSize = true;
            LblProductTName.ForeColor = Color.FromArgb(163, 0, 34);
            LblProductTName.Location = new Point(7, 55);
            LblProductTName.Name = "LblProductTName";
            LblProductTName.Size = new Size(180, 19);
            LblProductTName.TabIndex = 2;
            LblProductTName.Text = "Product Tamil Name";
            // 
            // LblProductAlternateName
            // 
            LblProductAlternateName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            LblProductAlternateName.AutoSize = true;
            LblProductAlternateName.ForeColor = Color.FromArgb(163, 0, 34);
            LblProductAlternateName.Location = new Point(7, 98);
            LblProductAlternateName.Name = "LblProductAlternateName";
            LblProductAlternateName.Size = new Size(180, 19);
            LblProductAlternateName.TabIndex = 4;
            LblProductAlternateName.Text = "Alternate Name";
            // 
            // TxtProductName
            // 
            TxtProductName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            TxtProductName.BackColor = Color.White;
            TxtProductName.ForeColor = Color.DarkGreen;
            TxtProductName.Location = new Point(193, 8);
            TxtProductName.Margin = new Padding(3, 2, 3, 2);
            TxtProductName.MaxLength = 50;
            TxtProductName.Name = "TxtProductName";
            TxtProductName.Size = new Size(253, 27);
            TxtProductName.TabIndex = 1;
            TxtProductName.TextChanged += TxtProductName_TextChanged;
            TxtProductName.Enter += TextBox_Enter;
            TxtProductName.Leave += TextBox_Leave;
            // 
            // TxtProductTamilName
            // 
            TxtProductTamilName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            TxtProductTamilName.BackColor = Color.White;
            TxtProductTamilName.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point);
            TxtProductTamilName.ForeColor = Color.DarkGreen;
            TxtProductTamilName.Location = new Point(193, 54);
            TxtProductTamilName.Margin = new Padding(3, 2, 3, 2);
            TxtProductTamilName.MaxLength = 50;
            TxtProductTamilName.Name = "TxtProductTamilName";
            TxtProductTamilName.Size = new Size(253, 21);
            TxtProductTamilName.TabIndex = 3;
            TxtProductTamilName.Enter += TextBox_Enter;
            TxtProductTamilName.Leave += TextBox_Leave;
            TxtProductTamilName.Validating += TxtProductTamilName_Validating;
            // 
            // TxtProductAlternateName
            // 
            TxtProductAlternateName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            TxtProductAlternateName.BackColor = Color.White;
            TxtProductAlternateName.ForeColor = Color.DarkGreen;
            TxtProductAlternateName.Location = new Point(193, 94);
            TxtProductAlternateName.Margin = new Padding(3, 2, 3, 2);
            TxtProductAlternateName.MaxLength = 50;
            TxtProductAlternateName.Name = "TxtProductAlternateName";
            TxtProductAlternateName.Size = new Size(253, 27);
            TxtProductAlternateName.TabIndex = 5;
            TxtProductAlternateName.Enter += TextBox_Enter;
            TxtProductAlternateName.Leave += TextBox_Leave;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 3;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tableLayoutPanel2.Controls.Add(BtnSave, 1, 0);
            tableLayoutPanel2.Controls.Add(BtnCancel, 2, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(190, 688);
            tableLayoutPanel2.Margin = new Padding(0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Size = new Size(259, 43);
            tableLayoutPanel2.TabIndex = 27;
            // 
            // BtnSave
            // 
            BtnSave.BackColor = SystemColors.Control;
            BtnSave.Dock = DockStyle.Fill;
            BtnSave.FlatStyle = FlatStyle.Popup;
            BtnSave.ForeColor = Color.DarkGreen;
            BtnSave.Location = new Point(28, 2);
            BtnSave.Margin = new Padding(3, 2, 3, 2);
            BtnSave.Name = "BtnSave";
            BtnSave.Size = new Size(110, 39);
            BtnSave.TabIndex = 0;
            BtnSave.Text = "&Save";
            BtnSave.UseVisualStyleBackColor = false;
            BtnSave.Click += BtnSave_Click;
            // 
            // BtnCancel
            // 
            BtnCancel.BackColor = SystemColors.Control;
            BtnCancel.Dock = DockStyle.Fill;
            BtnCancel.FlatStyle = FlatStyle.Popup;
            BtnCancel.ForeColor = Color.Red;
            BtnCancel.Location = new Point(144, 2);
            BtnCancel.Margin = new Padding(3, 2, 3, 2);
            BtnCancel.Name = "BtnCancel";
            BtnCancel.Size = new Size(112, 39);
            BtnCancel.TabIndex = 1;
            BtnCancel.Text = "&Cancel";
            BtnCancel.UseVisualStyleBackColor = false;
            BtnCancel.Click += BtnCancel_Click;
            // 
            // TxtBarcode
            // 
            TxtBarcode.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            TxtBarcode.BackColor = Color.White;
            TxtBarcode.ForeColor = Color.DarkGreen;
            TxtBarcode.Location = new Point(193, 137);
            TxtBarcode.Margin = new Padding(3, 2, 3, 2);
            TxtBarcode.MaxLength = 50;
            TxtBarcode.Name = "TxtBarcode";
            TxtBarcode.Size = new Size(253, 27);
            TxtBarcode.TabIndex = 7;
            TxtBarcode.Enter += TextBox_Enter;
            TxtBarcode.KeyDown += TxtBarcode_KeyDown;
            TxtBarcode.Leave += TextBox_Leave;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(163, 0, 34);
            label1.Location = new Point(7, 141);
            label1.Name = "label1";
            label1.Size = new Size(180, 19);
            label1.TabIndex = 6;
            label1.Text = "Barcode";
            // 
            // TxtBarcodeGrid
            // 
            TxtBarcodeGrid.AllowUserToAddRows = false;
            TxtBarcodeGrid.AllowUserToResizeRows = false;
            TxtBarcodeGrid.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(163, 0, 34);
            dataGridViewCellStyle1.SelectionBackColor = Color.White;
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(163, 0, 34);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            TxtBarcodeGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            TxtBarcodeGrid.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, deleteColumn });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.White;
            dataGridViewCellStyle2.SelectionForeColor = Color.DarkGreen;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            TxtBarcodeGrid.DefaultCellStyle = dataGridViewCellStyle2;
            TxtBarcodeGrid.Dock = DockStyle.Fill;
            TxtBarcodeGrid.EnableHeadersVisualStyles = false;
            TxtBarcodeGrid.Location = new Point(193, 175);
            TxtBarcodeGrid.Name = "TxtBarcodeGrid";
            TxtBarcodeGrid.RowHeadersVisible = false;
            tableLayoutPanel1.SetRowSpan(TxtBarcodeGrid, 3);
            TxtBarcodeGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            TxtBarcodeGrid.Size = new Size(253, 123);
            TxtBarcodeGrid.StandardTab = true;
            TxtBarcodeGrid.TabIndex = 8;
            TxtBarcodeGrid.CellClick += TxtBarcodeGrid_CellClick;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn1.HeaderText = "Barcode";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Date";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.Visible = false;
            // 
            // deleteColumn
            // 
            deleteColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            deleteColumn.HeaderText = "Delete";
            deleteColumn.MinimumWidth = 55;
            deleteColumn.Name = "deleteColumn";
            deleteColumn.Text = "Delete";
            deleteColumn.UseColumnTextForButtonValue = true;
            deleteColumn.Width = 59;
            // 
            // CmbCategoryType
            // 
            CmbCategoryType.Anchor = AnchorStyles.Left;
            CmbCategoryType.BackColor = Color.White;
            CmbCategoryType.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbCategoryType.FlatStyle = FlatStyle.Flat;
            CmbCategoryType.ForeColor = Color.DarkGreen;
            CmbCategoryType.FormattingEnabled = true;
            CmbCategoryType.Location = new Point(193, 352);
            CmbCategoryType.Margin = new Padding(3, 2, 3, 2);
            CmbCategoryType.Name = "CmbCategoryType";
            CmbCategoryType.Size = new Size(180, 27);
            CmbCategoryType.TabIndex = 12;
            CmbCategoryType.SelectedIndexChanged += CmbCategoryType_SelectedIndexChanged;
            CmbCategoryType.Enter += ComboBox_Enter;
            CmbCategoryType.Leave += ComboBox_Leave;
            // 
            // LblQtyType
            // 
            LblQtyType.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            LblQtyType.AutoSize = true;
            LblQtyType.ForeColor = Color.FromArgb(163, 0, 34);
            LblQtyType.Location = new Point(7, 399);
            LblQtyType.Name = "LblQtyType";
            LblQtyType.Size = new Size(180, 19);
            LblQtyType.TabIndex = 13;
            LblQtyType.Text = "QauntityType";
            // 
            // CmbQtyType
            // 
            CmbQtyType.Anchor = AnchorStyles.Left;
            CmbQtyType.BackColor = Color.White;
            CmbQtyType.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbQtyType.FlatStyle = FlatStyle.Flat;
            CmbQtyType.ForeColor = Color.DarkGreen;
            CmbQtyType.FormattingEnabled = true;
            CmbQtyType.Location = new Point(193, 395);
            CmbQtyType.Margin = new Padding(3, 2, 3, 2);
            CmbQtyType.Name = "CmbQtyType";
            CmbQtyType.Size = new Size(106, 27);
            CmbQtyType.TabIndex = 14;
            CmbQtyType.SelectedIndexChanged += CmbQtyType_SelectedIndexChanged;
            CmbQtyType.Enter += ComboBox_Enter;
            CmbQtyType.Leave += ComboBox_Leave;
            // 
            // LblCategoryType
            // 
            LblCategoryType.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            LblCategoryType.AutoSize = true;
            LblCategoryType.ForeColor = Color.FromArgb(163, 0, 34);
            LblCategoryType.Location = new Point(7, 356);
            LblCategoryType.Name = "LblCategoryType";
            LblCategoryType.Size = new Size(180, 19);
            LblCategoryType.TabIndex = 11;
            LblCategoryType.Text = "Category Type";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(163, 0, 34);
            label3.Location = new Point(7, 313);
            label3.Name = "label3";
            label3.Size = new Size(180, 19);
            label3.TabIndex = 9;
            label3.Text = "Brand Name";
            // 
            // comboBox1
            // 
            comboBox1.Anchor = AnchorStyles.Left;
            comboBox1.BackColor = Color.White;
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FlatStyle = FlatStyle.Flat;
            comboBox1.ForeColor = Color.DarkGreen;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(193, 309);
            comboBox1.Margin = new Padding(3, 2, 3, 2);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(253, 27);
            comboBox1.TabIndex = 10;
            comboBox1.SelectedIndexChanged += CmbCategoryType_SelectedIndexChanged;
            comboBox1.Enter += ComboBox_Enter;
            comboBox1.Leave += ComboBox_Leave;
            // 
            // comboBox2
            // 
            comboBox2.Anchor = AnchorStyles.Left;
            comboBox2.BackColor = Color.White;
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.FlatStyle = FlatStyle.Flat;
            comboBox2.ForeColor = Color.DarkGreen;
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(193, 438);
            comboBox2.Margin = new Padding(3, 2, 3, 2);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(106, 27);
            comboBox2.TabIndex = 16;
            comboBox2.SelectedIndexChanged += CmbCategoryType_SelectedIndexChanged;
            comboBox2.Enter += ComboBox_Enter;
            comboBox2.Leave += ComboBox_Leave;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(163, 0, 34);
            label4.Location = new Point(7, 442);
            label4.Name = "label4";
            label4.Size = new Size(180, 19);
            label4.TabIndex = 15;
            label4.Text = "GST Slab";
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Left;
            textBox1.BackColor = Color.White;
            textBox1.ForeColor = Color.DarkGreen;
            textBox1.Location = new Point(193, 481);
            textBox1.MaxLength = 8;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 27);
            textBox1.TabIndex = 18;
            textBox1.Enter += TextBox_Enter;
            textBox1.KeyPress += HSNCode_KeyPress;
            textBox1.Leave += TextBox_Leave;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(163, 0, 34);
            label5.Location = new Point(7, 485);
            label5.Name = "label5";
            label5.Size = new Size(180, 19);
            label5.TabIndex = 17;
            label5.Text = "HSN Code";
            // 
            // LblMaintainStock
            // 
            LblMaintainStock.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            LblMaintainStock.AutoSize = true;
            LblMaintainStock.ForeColor = Color.FromArgb(163, 0, 34);
            LblMaintainStock.Location = new Point(7, 528);
            LblMaintainStock.Name = "LblMaintainStock";
            LblMaintainStock.Size = new Size(180, 19);
            LblMaintainStock.TabIndex = 19;
            LblMaintainStock.Text = "Maintain Stock";
            // 
            // CmbMaintainStock
            // 
            CmbMaintainStock.Anchor = AnchorStyles.Left;
            CmbMaintainStock.BackColor = Color.White;
            CmbMaintainStock.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbMaintainStock.FlatStyle = FlatStyle.Flat;
            CmbMaintainStock.ForeColor = Color.DarkGreen;
            CmbMaintainStock.FormattingEnabled = true;
            CmbMaintainStock.Location = new Point(193, 526);
            CmbMaintainStock.Margin = new Padding(3, 2, 3, 2);
            CmbMaintainStock.Name = "CmbMaintainStock";
            CmbMaintainStock.Size = new Size(106, 27);
            CmbMaintainStock.TabIndex = 20;
            CmbMaintainStock.SelectedIndexChanged += CmbMaintainStock_SelectedIndexChanged;
            CmbMaintainStock.Enter += ComboBox_Enter;
            CmbMaintainStock.Leave += ComboBox_Leave;
            // 
            // LblCBORateMaster
            // 
            LblCBORateMaster.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            LblCBORateMaster.AutoSize = true;
            LblCBORateMaster.ForeColor = Color.FromArgb(163, 0, 34);
            LblCBORateMaster.Location = new Point(7, 561);
            LblCBORateMaster.Name = "LblCBORateMaster";
            LblCBORateMaster.Size = new Size(180, 38);
            LblCBORateMaster.TabIndex = 21;
            LblCBORateMaster.Text = "Calc Based On Rate Master";
            // 
            // CmbCBORateMaster
            // 
            CmbCBORateMaster.Anchor = AnchorStyles.Left;
            CmbCBORateMaster.BackColor = Color.White;
            CmbCBORateMaster.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbCBORateMaster.FlatStyle = FlatStyle.Flat;
            CmbCBORateMaster.ForeColor = Color.DarkGreen;
            CmbCBORateMaster.FormattingEnabled = true;
            CmbCBORateMaster.Location = new Point(193, 567);
            CmbCBORateMaster.Margin = new Padding(3, 2, 3, 2);
            CmbCBORateMaster.Name = "CmbCBORateMaster";
            CmbCBORateMaster.Size = new Size(106, 27);
            CmbCBORateMaster.TabIndex = 22;
            CmbCBORateMaster.Enter += ComboBox_Enter;
            CmbCBORateMaster.Leave += ComboBox_Leave;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(163, 0, 34);
            label2.Location = new Point(7, 604);
            label2.Name = "label2";
            label2.Size = new Size(180, 38);
            label2.TabIndex = 23;
            label2.Text = "Allow Rate Change in POS";
            // 
            // CmbAllowRateChange
            // 
            CmbAllowRateChange.Anchor = AnchorStyles.Left;
            CmbAllowRateChange.BackColor = Color.White;
            CmbAllowRateChange.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbAllowRateChange.FlatStyle = FlatStyle.Flat;
            CmbAllowRateChange.ForeColor = Color.DarkGreen;
            CmbAllowRateChange.FormattingEnabled = true;
            CmbAllowRateChange.Location = new Point(193, 610);
            CmbAllowRateChange.Margin = new Padding(3, 2, 3, 2);
            CmbAllowRateChange.Name = "CmbAllowRateChange";
            CmbAllowRateChange.Size = new Size(106, 27);
            CmbAllowRateChange.TabIndex = 24;
            CmbAllowRateChange.Enter += ComboBox_Enter;
            CmbAllowRateChange.Leave += ComboBox_Leave;
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label9.AutoSize = true;
            label9.ForeColor = Color.FromArgb(163, 0, 34);
            label9.Location = new Point(7, 657);
            label9.Name = "label9";
            label9.Size = new Size(180, 19);
            label9.TabIndex = 25;
            label9.Text = "Active";
            // 
            // CmbActive
            // 
            CmbActive.Anchor = AnchorStyles.Left;
            CmbActive.BackColor = Color.White;
            CmbActive.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbActive.FlatStyle = FlatStyle.Flat;
            CmbActive.ForeColor = Color.DarkGreen;
            CmbActive.FormattingEnabled = true;
            CmbActive.Location = new Point(193, 653);
            CmbActive.Margin = new Padding(3, 2, 3, 2);
            CmbActive.Name = "CmbActive";
            CmbActive.Size = new Size(106, 27);
            CmbActive.TabIndex = 26;
            CmbActive.Enter += ComboBox_Enter;
            CmbActive.Leave += ComboBox_Leave;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(tableLayoutPanel3);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(489, 25);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            TlpMain.SetRowSpan(panel2, 3);
            panel2.Size = new Size(871, 761);
            panel2.TabIndex = 1;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 1;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Controls.Add(DGView, 0, 1);
            tableLayoutPanel3.Controls.Add(tableLayoutPanel4, 0, 2);
            tableLayoutPanel3.Controls.Add(PanelFilter, 0, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(0, 0);
            tableLayoutPanel3.Margin = new Padding(3, 2, 3, 2);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 3;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 73F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 7F));
            tableLayoutPanel3.Size = new Size(869, 759);
            tableLayoutPanel3.TabIndex = 0;
            // 
            // DGView
            // 
            DGView.AllowUserToAddRows = false;
            DGView.AllowUserToDeleteRows = false;
            DGView.BackgroundColor = SystemColors.Control;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Calibri", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(224, 224, 224);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            DGView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            DGView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Calibri", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            dataGridViewCellStyle4.ForeColor = Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(224, 224, 224);
            dataGridViewCellStyle4.SelectionForeColor = Color.ForestGreen;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            DGView.DefaultCellStyle = dataGridViewCellStyle4;
            DGView.Dock = DockStyle.Fill;
            DGView.Location = new Point(4, 153);
            DGView.Margin = new Padding(4, 2, 3, 2);
            DGView.MultiSelect = false;
            DGView.Name = "DGView";
            DGView.ReadOnly = true;
            DGView.RowHeadersVisible = false;
            DGView.RowTemplate.Height = 25;
            DGView.Size = new Size(862, 550);
            DGView.TabIndex = 0;
            DGView.CellEnter += DGView_CellEnter;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 4;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68.0851059F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10.638298F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10.638298F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10.638298F));
            tableLayoutPanel4.Controls.Add(BtnExit, 3, 0);
            tableLayoutPanel4.Controls.Add(BtnEdit, 2, 0);
            tableLayoutPanel4.Controls.Add(BtnDelete, 1, 0);
            tableLayoutPanel4.Controls.Add(LblHelp, 0, 0);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new Point(3, 707);
            tableLayoutPanel4.Margin = new Padding(3, 2, 3, 2);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 1;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel4.Size = new Size(863, 50);
            tableLayoutPanel4.TabIndex = 1;
            // 
            // BtnExit
            // 
            BtnExit.BackColor = SystemColors.Control;
            BtnExit.Dock = DockStyle.Fill;
            BtnExit.ForeColor = Color.Crimson;
            BtnExit.Location = new Point(772, 2);
            BtnExit.Margin = new Padding(3, 2, 3, 2);
            BtnExit.Name = "BtnExit";
            BtnExit.Size = new Size(88, 46);
            BtnExit.TabIndex = 3;
            BtnExit.Text = "E&xit";
            BtnExit.UseVisualStyleBackColor = false;
            BtnExit.Click += BtnExit_Click;
            // 
            // BtnEdit
            // 
            BtnEdit.BackColor = SystemColors.Control;
            BtnEdit.Dock = DockStyle.Fill;
            BtnEdit.ForeColor = Color.Brown;
            BtnEdit.Location = new Point(681, 2);
            BtnEdit.Margin = new Padding(3, 2, 3, 2);
            BtnEdit.Name = "BtnEdit";
            BtnEdit.Size = new Size(85, 46);
            BtnEdit.TabIndex = 2;
            BtnEdit.Text = "&Edit";
            BtnEdit.UseVisualStyleBackColor = false;
            BtnEdit.Click += BtnEdit_Click;
            // 
            // BtnDelete
            // 
            BtnDelete.BackColor = SystemColors.Control;
            BtnDelete.Dock = DockStyle.Fill;
            BtnDelete.ForeColor = Color.IndianRed;
            BtnDelete.Location = new Point(590, 2);
            BtnDelete.Margin = new Padding(3, 2, 3, 2);
            BtnDelete.Name = "BtnDelete";
            BtnDelete.Size = new Size(85, 46);
            BtnDelete.TabIndex = 1;
            BtnDelete.Text = "Delete";
            BtnDelete.UseVisualStyleBackColor = false;
            BtnDelete.Visible = false;
            // 
            // LblHelp
            // 
            LblHelp.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            LblHelp.AutoSize = true;
            LblHelp.Font = new Font("Calibri", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            LblHelp.Location = new Point(3, 17);
            LblHelp.Name = "LblHelp";
            LblHelp.Size = new Size(581, 15);
            LblHelp.TabIndex = 0;
            LblHelp.Text = "Focus : Ctrl + G => Grid View && F1 => Filter";
            // 
            // PanelFilter
            // 
            PanelFilter.BorderStyle = BorderStyle.FixedSingle;
            PanelFilter.Controls.Add(tableLayoutPanel5);
            PanelFilter.Dock = DockStyle.Fill;
            PanelFilter.Location = new Point(3, 2);
            PanelFilter.Margin = new Padding(3, 2, 3, 2);
            PanelFilter.Name = "PanelFilter";
            PanelFilter.Size = new Size(863, 147);
            PanelFilter.TabIndex = 0;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 10;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 2.27260351F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15.1506824F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15.1506853F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 2.272603F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15.1506853F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15.1506853F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 2.276947F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15.1506786F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15.1518221F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 2.272603F));
            tableLayoutPanel5.Controls.Add(LblFilterCatType, 1, 1);
            tableLayoutPanel5.Controls.Add(CmbFilterCategoryType, 2, 1);
            tableLayoutPanel5.Controls.Add(CmbFilterQtyType, 5, 1);
            tableLayoutPanel5.Controls.Add(LblFilterActive, 1, 2);
            tableLayoutPanel5.Controls.Add(CmbFilterActive, 2, 2);
            tableLayoutPanel5.Controls.Add(LblFilterProduct, 4, 2);
            tableLayoutPanel5.Controls.Add(TxtFilterProduct, 5, 2);
            tableLayoutPanel5.Controls.Add(LblFilters, 0, 0);
            tableLayoutPanel5.Controls.Add(LblFilterQtyType, 4, 1);
            tableLayoutPanel5.Controls.Add(label10, 7, 1);
            tableLayoutPanel5.Controls.Add(CmbFilterMaintainStock, 8, 1);
            tableLayoutPanel5.Dock = DockStyle.Fill;
            tableLayoutPanel5.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point);
            tableLayoutPanel5.Location = new Point(0, 0);
            tableLayoutPanel5.Margin = new Padding(3, 2, 3, 2);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 3;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            tableLayoutPanel5.Size = new Size(861, 145);
            tableLayoutPanel5.TabIndex = 0;
            // 
            // LblFilterCatType
            // 
            LblFilterCatType.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            LblFilterCatType.AutoSize = true;
            LblFilterCatType.ForeColor = Color.FromArgb(163, 0, 34);
            LblFilterCatType.Location = new Point(22, 48);
            LblFilterCatType.Name = "LblFilterCatType";
            LblFilterCatType.Size = new Size(124, 19);
            LblFilterCatType.TabIndex = 1;
            LblFilterCatType.Text = "Category Type";
            // 
            // CmbFilterCategoryType
            // 
            CmbFilterCategoryType.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            CmbFilterCategoryType.BackColor = Color.White;
            CmbFilterCategoryType.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbFilterCategoryType.FlatStyle = FlatStyle.Flat;
            CmbFilterCategoryType.ForeColor = Color.DarkGreen;
            CmbFilterCategoryType.FormattingEnabled = true;
            CmbFilterCategoryType.Location = new Point(152, 46);
            CmbFilterCategoryType.Margin = new Padding(3, 2, 3, 2);
            CmbFilterCategoryType.Name = "CmbFilterCategoryType";
            CmbFilterCategoryType.Size = new Size(124, 27);
            CmbFilterCategoryType.TabIndex = 2;
            CmbFilterCategoryType.SelectedIndexChanged += CmbFilterQtyType_SelectedIndexChanged;
            CmbFilterCategoryType.Enter += ComboBox_Enter;
            CmbFilterCategoryType.Leave += ComboBox_Leave;
            // 
            // CmbFilterQtyType
            // 
            CmbFilterQtyType.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            CmbFilterQtyType.BackColor = Color.White;
            CmbFilterQtyType.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbFilterQtyType.FlatStyle = FlatStyle.Flat;
            CmbFilterQtyType.ForeColor = Color.DarkGreen;
            CmbFilterQtyType.FormattingEnabled = true;
            CmbFilterQtyType.Location = new Point(431, 46);
            CmbFilterQtyType.Margin = new Padding(3, 2, 3, 2);
            CmbFilterQtyType.Name = "CmbFilterQtyType";
            CmbFilterQtyType.Size = new Size(124, 27);
            CmbFilterQtyType.TabIndex = 4;
            CmbFilterQtyType.SelectedIndexChanged += CmbFilterQtyType_SelectedIndexChanged;
            CmbFilterQtyType.Enter += ComboBox_Enter;
            CmbFilterQtyType.Leave += ComboBox_Leave;
            // 
            // LblFilterActive
            // 
            LblFilterActive.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            LblFilterActive.AutoSize = true;
            LblFilterActive.ForeColor = Color.FromArgb(163, 0, 34);
            LblFilterActive.Location = new Point(22, 106);
            LblFilterActive.Name = "LblFilterActive";
            LblFilterActive.Size = new Size(124, 19);
            LblFilterActive.TabIndex = 7;
            LblFilterActive.Text = "Active";
            // 
            // CmbFilterActive
            // 
            CmbFilterActive.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            CmbFilterActive.BackColor = Color.White;
            CmbFilterActive.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbFilterActive.FlatStyle = FlatStyle.Flat;
            CmbFilterActive.ForeColor = Color.DarkGreen;
            CmbFilterActive.FormattingEnabled = true;
            CmbFilterActive.Location = new Point(152, 104);
            CmbFilterActive.Margin = new Padding(3, 2, 3, 2);
            CmbFilterActive.Name = "CmbFilterActive";
            CmbFilterActive.Size = new Size(124, 27);
            CmbFilterActive.TabIndex = 8;
            CmbFilterActive.SelectedIndexChanged += CmbFilterQtyType_SelectedIndexChanged;
            CmbFilterActive.Enter += ComboBox_Enter;
            CmbFilterActive.Leave += ComboBox_Leave;
            // 
            // LblFilterProduct
            // 
            LblFilterProduct.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            LblFilterProduct.AutoSize = true;
            LblFilterProduct.ForeColor = Color.FromArgb(163, 0, 34);
            LblFilterProduct.Location = new Point(301, 106);
            LblFilterProduct.Name = "LblFilterProduct";
            LblFilterProduct.Size = new Size(124, 19);
            LblFilterProduct.TabIndex = 9;
            LblFilterProduct.Text = "Product Search";
            // 
            // TxtFilterProduct
            // 
            TxtFilterProduct.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            TxtFilterProduct.BackColor = Color.White;
            tableLayoutPanel5.SetColumnSpan(TxtFilterProduct, 4);
            TxtFilterProduct.ForeColor = Color.DarkGreen;
            TxtFilterProduct.Location = new Point(431, 102);
            TxtFilterProduct.Margin = new Padding(3, 2, 3, 2);
            TxtFilterProduct.MaxLength = 25;
            TxtFilterProduct.Name = "TxtFilterProduct";
            TxtFilterProduct.Size = new Size(403, 27);
            TxtFilterProduct.TabIndex = 10;
            TxtFilterProduct.TextChanged += TxtFilterProduct_TextChanged;
            TxtFilterProduct.Enter += TextBox_Enter;
            TxtFilterProduct.Leave += TextBox_Leave;
            // 
            // LblFilters
            // 
            LblFilters.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            LblFilters.AutoSize = true;
            tableLayoutPanel5.SetColumnSpan(LblFilters, 2);
            LblFilters.Font = new Font("Calibri", 12F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point);
            LblFilters.ForeColor = Color.DarkGreen;
            LblFilters.Location = new Point(3, 5);
            LblFilters.Name = "LblFilters";
            LblFilters.Size = new Size(143, 19);
            LblFilters.TabIndex = 0;
            LblFilters.Text = "Filters";
            // 
            // LblFilterQtyType
            // 
            LblFilterQtyType.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            LblFilterQtyType.AutoSize = true;
            LblFilterQtyType.ForeColor = Color.FromArgb(163, 0, 34);
            LblFilterQtyType.Location = new Point(301, 48);
            LblFilterQtyType.Name = "LblFilterQtyType";
            LblFilterQtyType.Size = new Size(124, 19);
            LblFilterQtyType.TabIndex = 3;
            LblFilterQtyType.Text = "Quantity Type";
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label10.AutoSize = true;
            label10.ForeColor = Color.FromArgb(163, 0, 34);
            label10.Location = new Point(580, 48);
            label10.Name = "label10";
            label10.Size = new Size(124, 19);
            label10.TabIndex = 5;
            label10.Text = "Maintain Stock";
            // 
            // CmbFilterMaintainStock
            // 
            CmbFilterMaintainStock.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            CmbFilterMaintainStock.BackColor = Color.White;
            CmbFilterMaintainStock.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbFilterMaintainStock.FlatStyle = FlatStyle.Flat;
            CmbFilterMaintainStock.ForeColor = Color.DarkGreen;
            CmbFilterMaintainStock.FormattingEnabled = true;
            CmbFilterMaintainStock.Location = new Point(710, 46);
            CmbFilterMaintainStock.Margin = new Padding(3, 2, 3, 2);
            CmbFilterMaintainStock.Name = "CmbFilterMaintainStock";
            CmbFilterMaintainStock.Size = new Size(124, 27);
            CmbFilterMaintainStock.TabIndex = 6;
            CmbFilterMaintainStock.SelectedIndexChanged += CmbFilterMaintainStock_SelectedIndexChanged;
            CmbFilterMaintainStock.Enter += ComboBox_Enter;
            CmbFilterMaintainStock.Leave += ComboBox_Leave;
            // 
            // ErrorProvider
            // 
            ErrorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            ErrorProvider.ContainerControl = this;
            // 
            // FrmProduct
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1379, 814);
            Controls.Add(TlpMain);
            Font = new Font("Calibri", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            ForeColor = Color.Black;
            FormBorderStyle = FormBorderStyle.None;
            KeyPreview = true;
            Name = "FrmProduct";
            Text = "Product - Master";
            Activated += FrmProduct_Activated;
            Load += FrmProduct_Load;
            KeyDown += FrmProduct_KeyDown;
            TlpMain.ResumeLayout(false);
            panel1.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)TxtBarcodeGrid).EndInit();
            panel2.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DGView).EndInit();
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            PanelFilter.ResumeLayout(false);
            tableLayoutPanel5.ResumeLayout(false);
            tableLayoutPanel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ErrorProvider).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel TlpMain;
        private Panel panel1;
        private TableLayoutPanel tableLayoutPanel1;
        private Label LblProductName;
        private Label LblProductTName;
        private Label LblProductAlternateName;
        private Label LblCategoryType;
        private Label LblQtyType;
        private Label LblCBORateMaster;
        private TableLayoutPanel tableLayoutPanel2;
        private Button BtnSave;
        private Button BtnCancel;
        private TextBox TxtProductName;
        private TextBox TxtProductTamilName;
        private TextBox TxtProductAlternateName;
        private ComboBox CmbCategoryType;
        private ComboBox CmbQtyType;
        private ComboBox CmbCBORateMaster;
        private DataGridView DGView;
        private Panel panel2;
        private TableLayoutPanel tableLayoutPanel4;
        private Button BtnEdit;
        private Button BtnDelete;
        private TableLayoutPanel tableLayoutPanel3;
        private Button BtnExit;
        private TableLayoutPanel tableLayoutPanel5;
        private Label LblFilterCatType;
        private Label LblFilterActive;
        private Label LblFilterProduct;
        private Label LblFilterQtyType;
        private ComboBox CmbFilterCategoryType;
        private ComboBox CmbFilterQtyType;
        private ComboBox CmbFilterActive;
        private TextBox TxtFilterProduct;
        private Panel PanelFilter;
        private Label LblFilters;
        private ErrorProvider ErrorProvider;
        private Label LblHelp;
        private Label label1;
        private TextBox TxtBarcode;
        private ComboBox CmbAllowRateChange;
        private Label label2;
        private Label LblMaintainStock;
        private ComboBox CmbMaintainStock;
        private Label label9;
        private ComboBox CmbActive;
        private Label label10;
        private ComboBox CmbFilterMaintainStock;
        private DataGridView TxtBarcodeGrid;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewButtonColumn deleteColumn;
        private Label label3;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private Label label4;
        private Label label5;
        private TextBox textBox1;
    }
}