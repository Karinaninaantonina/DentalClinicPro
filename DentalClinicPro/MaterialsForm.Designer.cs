namespace DentalClinicPro
{
    partial class MaterialsForm
    {
        /// <summary>
        /// Обов'язкова змінна конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Звільнення всіх ресурсів, що використовуються.
        /// </summary>
        /// <param name="disposing">true, якщо керовані ресурси слід видалити; інакше false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматично створений конструктором форм Windows

        /// <summary>
        /// Метод, необхідний для підтримки конструктора — не змінюйте
        /// вміст цього методу за допомогою редактора коду.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tabMaterials = new System.Windows.Forms.TabControl();
            this.tabStock = new System.Windows.Forms.TabPage();
            this.dgvMaterials = new System.Windows.Forms.DataGridView();
            this.panelRight = new System.Windows.Forms.Panel();
            this.groupMaterial = new System.Windows.Forms.GroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cbCategory = new System.Windows.Forms.ComboBox();
            this.lblUnit = new System.Windows.Forms.Label();
            this.cbUnit = new System.Windows.Forms.ComboBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblMinQuantity = new System.Windows.Forms.Label();
            this.numMinQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblPrice = new System.Windows.Forms.Label();
            this.numPrice = new System.Windows.Forms.NumericUpDown();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.txtSupplier = new System.Windows.Forms.TextBox();
            this.lblExpiry = new System.Windows.Forms.Label();
            this.dtpExpiry = new System.Windows.Forms.DateTimePicker();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.groupMovement = new System.Windows.Forms.GroupBox();
            this.lblMoveQuantity = new System.Windows.Forms.Label();
            this.numMoveQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblTreatment = new System.Windows.Forms.Label();
            this.cbTreatment = new System.Windows.Forms.ComboBox();
            this.lblComment = new System.Windows.Forms.Label();
            this.txtComment = new System.Windows.Forms.TextBox();
            this.btnIncome = new System.Windows.Forms.Button();
            this.btnWriteOff = new System.Windows.Forms.Button();
            this.panelStockTop = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblTotalValue = new System.Windows.Forms.Label();
            this.tabHistory = new System.Windows.Forms.TabPage();
            this.dgvMovements = new System.Windows.Forms.DataGridView();
            this.panelHistoryTop = new System.Windows.Forms.Panel();
            this.chkOnlySelected = new System.Windows.Forms.CheckBox();
            this.btnRefreshHistory = new System.Windows.Forms.Button();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.tabMaterials.SuspendLayout();
            this.tabStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaterials)).BeginInit();
            this.panelRight.SuspendLayout();
            this.groupMaterial.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).BeginInit();
            this.groupMovement.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMoveQuantity)).BeginInit();
            this.panelStockTop.SuspendLayout();
            this.tabHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovements)).BeginInit();
            this.panelHistoryTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // tabMaterials
            // 
            this.tabMaterials.Controls.Add(this.tabStock);
            this.tabMaterials.Controls.Add(this.tabHistory);
            this.tabMaterials.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMaterials.SelectedIndex = 0;
            this.tabMaterials.Name = "tabMaterials";
            this.tabMaterials.TabIndex = 0;
            this.tabMaterials.SelectedIndexChanged += new System.EventHandler(this.tabMaterials_SelectedIndexChanged);
            // 
            // tabStock
            // 
            this.tabStock.Controls.Add(this.dgvMaterials);
            this.tabStock.Controls.Add(this.panelRight);
            this.tabStock.Controls.Add(this.panelStockTop);
            this.tabStock.Text = "Склад";
            this.tabStock.Padding = new System.Windows.Forms.Padding(8);
            this.tabStock.UseVisualStyleBackColor = true;
            this.tabStock.Name = "tabStock";
            this.tabStock.TabIndex = 0;
            // 
            // dgvMaterials
            // 
            this.dgvMaterials.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMaterials.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMaterials.Name = "dgvMaterials";
            this.dgvMaterials.TabIndex = 0;
            this.dgvMaterials.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMaterials_CellClick);
            this.dgvMaterials.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvMaterials_DataBindingComplete);
            // 
            // panelRight
            // 
            this.panelRight.Controls.Add(this.groupMaterial);
            this.panelRight.Controls.Add(this.groupMovement);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelRight.AutoScroll = true;
            this.panelRight.Size = new System.Drawing.Size(420, 600);
            this.panelRight.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.panelRight.Name = "panelRight";
            this.panelRight.TabIndex = 1;
            // 
            // groupMaterial
            // 
            this.groupMaterial.Controls.Add(this.lblName);
            this.groupMaterial.Controls.Add(this.txtName);
            this.groupMaterial.Controls.Add(this.lblCategory);
            this.groupMaterial.Controls.Add(this.cbCategory);
            this.groupMaterial.Controls.Add(this.lblUnit);
            this.groupMaterial.Controls.Add(this.cbUnit);
            this.groupMaterial.Controls.Add(this.lblQuantity);
            this.groupMaterial.Controls.Add(this.numQuantity);
            this.groupMaterial.Controls.Add(this.lblMinQuantity);
            this.groupMaterial.Controls.Add(this.numMinQuantity);
            this.groupMaterial.Controls.Add(this.lblPrice);
            this.groupMaterial.Controls.Add(this.numPrice);
            this.groupMaterial.Controls.Add(this.lblSupplier);
            this.groupMaterial.Controls.Add(this.txtSupplier);
            this.groupMaterial.Controls.Add(this.lblExpiry);
            this.groupMaterial.Controls.Add(this.dtpExpiry);
            this.groupMaterial.Controls.Add(this.btnNew);
            this.groupMaterial.Controls.Add(this.btnSave);
            this.groupMaterial.Text = "Матеріал";
            this.groupMaterial.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.groupMaterial.Padding = new System.Windows.Forms.Padding(10);
            this.groupMaterial.Location = new System.Drawing.Point(8, 0);
            this.groupMaterial.Size = new System.Drawing.Size(390, 360);
            this.groupMaterial.Name = "groupMaterial";
            this.groupMaterial.TabIndex = 0;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(15, 25);
            this.lblName.Text = "Назва *";
            this.lblName.Name = "lblName";
            this.lblName.TabIndex = 0;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(15, 47);
            this.txtName.Size = new System.Drawing.Size(355, 25);
            this.txtName.Name = "txtName";
            this.txtName.TabIndex = 1;
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(15, 78);
            this.lblCategory.Text = "Категорія *";
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.TabIndex = 2;
            // 
            // cbCategory
            // 
            this.cbCategory.Location = new System.Drawing.Point(15, 100);
            this.cbCategory.Size = new System.Drawing.Size(200, 25);
            this.cbCategory.FormattingEnabled = true;
            this.cbCategory.Name = "cbCategory";
            this.cbCategory.TabIndex = 3;
            this.cbCategory.Items.AddRange(new object[] {
            "Імпланти",
            "Пломбувальні матеріали",
            "Анестетики",
            "Коронки",
            "Стоматологічні цементи",
            "Інші витратні матеріали"});
            // 
            // lblUnit
            // 
            this.lblUnit.AutoSize = true;
            this.lblUnit.Location = new System.Drawing.Point(230, 78);
            this.lblUnit.Text = "Од. виміру *";
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.TabIndex = 4;
            // 
            // cbUnit
            // 
            this.cbUnit.Location = new System.Drawing.Point(230, 100);
            this.cbUnit.Size = new System.Drawing.Size(140, 25);
            this.cbUnit.FormattingEnabled = true;
            this.cbUnit.Name = "cbUnit";
            this.cbUnit.TabIndex = 5;
            this.cbUnit.Items.AddRange(new object[] {
            "шт.",
            "уп.",
            "шпр.",
            "карп.",
            "амп.",
            "пар",
            "мл",
            "г"});
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(15, 131);
            this.lblQuantity.Text = "Кількість";
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.TabIndex = 6;
            // 
            // numQuantity
            // 
            this.numQuantity.Location = new System.Drawing.Point(15, 153);
            this.numQuantity.Size = new System.Drawing.Size(110, 25);
            this.numQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numQuantity.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numQuantity.Maximum = new decimal(new int[] {100000, 0, 0, 0});
            this.numQuantity.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numQuantity.DecimalPlaces = 2;
            this.numQuantity.ThousandsSeparator = true;
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.TabIndex = 7;
            // 
            // lblMinQuantity
            // 
            this.lblMinQuantity.AutoSize = true;
            this.lblMinQuantity.Location = new System.Drawing.Point(135, 131);
            this.lblMinQuantity.Text = "Мін. залишок";
            this.lblMinQuantity.Name = "lblMinQuantity";
            this.lblMinQuantity.TabIndex = 8;
            // 
            // numMinQuantity
            // 
            this.numMinQuantity.Location = new System.Drawing.Point(135, 153);
            this.numMinQuantity.Size = new System.Drawing.Size(110, 25);
            this.numMinQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numMinQuantity.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numMinQuantity.Maximum = new decimal(new int[] {100000, 0, 0, 0});
            this.numMinQuantity.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numMinQuantity.DecimalPlaces = 2;
            this.numMinQuantity.ThousandsSeparator = true;
            this.numMinQuantity.Name = "numMinQuantity";
            this.numMinQuantity.TabIndex = 9;
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(255, 131);
            this.lblPrice.Text = "Ціна, грн";
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.TabIndex = 10;
            // 
            // numPrice
            // 
            this.numPrice.Location = new System.Drawing.Point(255, 153);
            this.numPrice.Size = new System.Drawing.Size(115, 25);
            this.numPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numPrice.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numPrice.Maximum = new decimal(new int[] {1000000, 0, 0, 0});
            this.numPrice.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numPrice.DecimalPlaces = 2;
            this.numPrice.ThousandsSeparator = true;
            this.numPrice.Name = "numPrice";
            this.numPrice.TabIndex = 11;
            // 
            // lblSupplier
            // 
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Location = new System.Drawing.Point(15, 184);
            this.lblSupplier.Text = "Постачальник";
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.TabIndex = 12;
            // 
            // txtSupplier
            // 
            this.txtSupplier.Location = new System.Drawing.Point(15, 206);
            this.txtSupplier.Size = new System.Drawing.Size(355, 25);
            this.txtSupplier.Name = "txtSupplier";
            this.txtSupplier.TabIndex = 13;
            // 
            // lblExpiry
            // 
            this.lblExpiry.AutoSize = true;
            this.lblExpiry.Location = new System.Drawing.Point(15, 237);
            this.lblExpiry.Text = "Термін придатності";
            this.lblExpiry.Name = "lblExpiry";
            this.lblExpiry.TabIndex = 14;
            // 
            // dtpExpiry
            // 
            this.dtpExpiry.Location = new System.Drawing.Point(15, 259);
            this.dtpExpiry.Size = new System.Drawing.Size(200, 25);
            this.dtpExpiry.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpExpiry.ShowCheckBox = true;
            this.dtpExpiry.Name = "dtpExpiry";
            this.dtpExpiry.TabIndex = 15;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(15, 300);
            this.btnNew.Size = new System.Drawing.Size(170, 34);
            this.btnNew.Text = "Новий";
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnNew.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnNew.Name = "btnNew";
            this.btnNew.TabIndex = 16;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(200, 300);
            this.btnSave.Size = new System.Drawing.Size(170, 34);
            this.btnSave.Text = "Зберегти";
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Name = "btnSave";
            this.btnSave.TabIndex = 17;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // groupMovement
            // 
            this.groupMovement.Controls.Add(this.lblMoveQuantity);
            this.groupMovement.Controls.Add(this.numMoveQuantity);
            this.groupMovement.Controls.Add(this.lblTreatment);
            this.groupMovement.Controls.Add(this.cbTreatment);
            this.groupMovement.Controls.Add(this.lblComment);
            this.groupMovement.Controls.Add(this.txtComment);
            this.groupMovement.Controls.Add(this.btnIncome);
            this.groupMovement.Controls.Add(this.btnWriteOff);
            this.groupMovement.Text = "Надходження / списання";
            this.groupMovement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.groupMovement.Padding = new System.Windows.Forms.Padding(10);
            this.groupMovement.Location = new System.Drawing.Point(8, 368);
            this.groupMovement.Size = new System.Drawing.Size(390, 250);
            this.groupMovement.Name = "groupMovement";
            this.groupMovement.TabIndex = 1;
            // 
            // lblMoveQuantity
            // 
            this.lblMoveQuantity.AutoSize = true;
            this.lblMoveQuantity.Location = new System.Drawing.Point(15, 25);
            this.lblMoveQuantity.Text = "Кількість *";
            this.lblMoveQuantity.Name = "lblMoveQuantity";
            this.lblMoveQuantity.TabIndex = 0;
            // 
            // numMoveQuantity
            // 
            this.numMoveQuantity.Location = new System.Drawing.Point(15, 47);
            this.numMoveQuantity.Size = new System.Drawing.Size(150, 25);
            this.numMoveQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numMoveQuantity.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numMoveQuantity.Maximum = new decimal(new int[] {100000, 0, 0, 0});
            this.numMoveQuantity.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numMoveQuantity.DecimalPlaces = 2;
            this.numMoveQuantity.ThousandsSeparator = true;
            this.numMoveQuantity.Value = new decimal(new int[] {1, 0, 0, 0});
            this.numMoveQuantity.Name = "numMoveQuantity";
            this.numMoveQuantity.TabIndex = 1;
            // 
            // lblTreatment
            // 
            this.lblTreatment.AutoSize = true;
            this.lblTreatment.Location = new System.Drawing.Point(15, 78);
            this.lblTreatment.Text = "Процедура (обов'язково для списання)";
            this.lblTreatment.Name = "lblTreatment";
            this.lblTreatment.TabIndex = 2;
            // 
            // cbTreatment
            // 
            this.cbTreatment.Location = new System.Drawing.Point(15, 100);
            this.cbTreatment.Size = new System.Drawing.Size(355, 25);
            this.cbTreatment.FormattingEnabled = true;
            this.cbTreatment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTreatment.Name = "cbTreatment";
            this.cbTreatment.TabIndex = 3;
            // 
            // lblComment
            // 
            this.lblComment.AutoSize = true;
            this.lblComment.Location = new System.Drawing.Point(15, 131);
            this.lblComment.Text = "Коментар";
            this.lblComment.Name = "lblComment";
            this.lblComment.TabIndex = 4;
            // 
            // txtComment
            // 
            this.txtComment.Location = new System.Drawing.Point(15, 153);
            this.txtComment.Size = new System.Drawing.Size(355, 25);
            this.txtComment.Name = "txtComment";
            this.txtComment.TabIndex = 5;
            // 
            // btnIncome
            // 
            this.btnIncome.Location = new System.Drawing.Point(15, 195);
            this.btnIncome.Size = new System.Drawing.Size(170, 34);
            this.btnIncome.Text = "Надходження";
            this.btnIncome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIncome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIncome.UseVisualStyleBackColor = false;
            this.btnIncome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnIncome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnIncome.Name = "btnIncome";
            this.btnIncome.TabIndex = 6;
            this.btnIncome.Click += new System.EventHandler(this.btnIncome_Click);
            // 
            // btnWriteOff
            // 
            this.btnWriteOff.Location = new System.Drawing.Point(200, 195);
            this.btnWriteOff.Size = new System.Drawing.Size(170, 34);
            this.btnWriteOff.Text = "Списання";
            this.btnWriteOff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWriteOff.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnWriteOff.UseVisualStyleBackColor = false;
            this.btnWriteOff.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnWriteOff.ForeColor = System.Drawing.Color.White;
            this.btnWriteOff.Name = "btnWriteOff";
            this.btnWriteOff.TabIndex = 7;
            this.btnWriteOff.Click += new System.EventHandler(this.btnWriteOff_Click);
            // 
            // panelStockTop
            // 
            this.panelStockTop.Controls.Add(this.lblSearch);
            this.panelStockTop.Controls.Add(this.txtSearch);
            this.panelStockTop.Controls.Add(this.lblTotalValue);
            this.panelStockTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelStockTop.Size = new System.Drawing.Size(1000, 50);
            this.panelStockTop.Name = "panelStockTop";
            this.panelStockTop.TabIndex = 2;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(0, 14);
            this.lblSearch.Text = "Пошук:";
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.TabIndex = 0;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(60, 10);
            this.txtSearch.Size = new System.Drawing.Size(260, 25);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // lblTotalValue
            // 
            this.lblTotalValue.AutoSize = true;
            this.lblTotalValue.Location = new System.Drawing.Point(340, 14);
            this.lblTotalValue.Text = "Загальна вартість залишків: 0,00 грн";
            this.lblTotalValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTotalValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.lblTotalValue.Name = "lblTotalValue";
            this.lblTotalValue.TabIndex = 2;
            // 
            // tabHistory
            // 
            this.tabHistory.Controls.Add(this.dgvMovements);
            this.tabHistory.Controls.Add(this.panelHistoryTop);
            this.tabHistory.Text = "Історія руху";
            this.tabHistory.Padding = new System.Windows.Forms.Padding(8);
            this.tabHistory.UseVisualStyleBackColor = true;
            this.tabHistory.Name = "tabHistory";
            this.tabHistory.TabIndex = 1;
            // 
            // dgvMovements
            // 
            this.dgvMovements.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMovements.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMovements.Name = "dgvMovements";
            this.dgvMovements.TabIndex = 0;
            // 
            // panelHistoryTop
            // 
            this.panelHistoryTop.Controls.Add(this.chkOnlySelected);
            this.panelHistoryTop.Controls.Add(this.btnRefreshHistory);
            this.panelHistoryTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHistoryTop.Size = new System.Drawing.Size(1000, 50);
            this.panelHistoryTop.Name = "panelHistoryTop";
            this.panelHistoryTop.TabIndex = 1;
            // 
            // chkOnlySelected
            // 
            this.chkOnlySelected.AutoSize = true;
            this.chkOnlySelected.Location = new System.Drawing.Point(0, 14);
            this.chkOnlySelected.Text = "Лише вибраний матеріал";
            this.chkOnlySelected.UseVisualStyleBackColor = true;
            this.chkOnlySelected.Name = "chkOnlySelected";
            this.chkOnlySelected.TabIndex = 0;
            this.chkOnlySelected.CheckedChanged += new System.EventHandler(this.chkOnlySelected_CheckedChanged);
            // 
            // btnRefreshHistory
            // 
            this.btnRefreshHistory.Location = new System.Drawing.Point(230, 8);
            this.btnRefreshHistory.Size = new System.Drawing.Size(120, 34);
            this.btnRefreshHistory.Text = "Оновити";
            this.btnRefreshHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefreshHistory.UseVisualStyleBackColor = false;
            this.btnRefreshHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnRefreshHistory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnRefreshHistory.Name = "btnRefreshHistory";
            this.btnRefreshHistory.TabIndex = 1;
            this.btnRefreshHistory.Click += new System.EventHandler(this.btnRefreshHistory_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // MaterialsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1050, 690);
            this.Controls.Add(this.tabMaterials);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Name = "MaterialsForm";
            this.Text = "Матеріали";
            this.Load += new System.EventHandler(this.MaterialsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaterials)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMoveQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovements)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.panelHistoryTop.ResumeLayout(false);
            this.panelHistoryTop.PerformLayout();
            this.tabHistory.ResumeLayout(false);
            this.tabHistory.PerformLayout();
            this.panelStockTop.ResumeLayout(false);
            this.panelStockTop.PerformLayout();
            this.groupMovement.ResumeLayout(false);
            this.groupMovement.PerformLayout();
            this.groupMaterial.ResumeLayout(false);
            this.groupMaterial.PerformLayout();
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            this.tabStock.ResumeLayout(false);
            this.tabStock.PerformLayout();
            this.tabMaterials.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabMaterials;
        private System.Windows.Forms.TabPage tabStock;
        private System.Windows.Forms.DataGridView dgvMaterials;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.GroupBox groupMaterial;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cbCategory;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.ComboBox cbUnit;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.Label lblMinQuantity;
        private System.Windows.Forms.NumericUpDown numMinQuantity;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.NumericUpDown numPrice;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.TextBox txtSupplier;
        private System.Windows.Forms.Label lblExpiry;
        private System.Windows.Forms.DateTimePicker dtpExpiry;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.GroupBox groupMovement;
        private System.Windows.Forms.Label lblMoveQuantity;
        private System.Windows.Forms.NumericUpDown numMoveQuantity;
        private System.Windows.Forms.Label lblTreatment;
        private System.Windows.Forms.ComboBox cbTreatment;
        private System.Windows.Forms.Label lblComment;
        private System.Windows.Forms.TextBox txtComment;
        private System.Windows.Forms.Button btnIncome;
        private System.Windows.Forms.Button btnWriteOff;
        private System.Windows.Forms.Panel panelStockTop;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblTotalValue;
        private System.Windows.Forms.TabPage tabHistory;
        private System.Windows.Forms.DataGridView dgvMovements;
        private System.Windows.Forms.Panel panelHistoryTop;
        private System.Windows.Forms.CheckBox chkOnlySelected;
        private System.Windows.Forms.Button btnRefreshHistory;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}
