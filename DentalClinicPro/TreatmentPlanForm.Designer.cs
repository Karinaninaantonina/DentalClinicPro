namespace DentalClinicPro
{
    partial class TreatmentPlanForm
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
            this.tableMain = new System.Windows.Forms.TableLayoutPanel();
            this.groupPlans = new System.Windows.Forms.GroupBox();
            this.dgvPlans = new System.Windows.Forms.DataGridView();
            this.panelPlanEdit = new System.Windows.Forms.Panel();
            this.lblPlanTitle = new System.Windows.Forms.Label();
            this.txtPlanTitle = new System.Windows.Forms.TextBox();
            this.lblPlanDoctor = new System.Windows.Forms.Label();
            this.cbPlanDoctor = new System.Windows.Forms.ComboBox();
            this.lblPlanStatus = new System.Windows.Forms.Label();
            this.cbPlanStatus = new System.Windows.Forms.ComboBox();
            this.btnNewPlan = new System.Windows.Forms.Button();
            this.btnSavePlan = new System.Windows.Forms.Button();
            this.btnDeletePlan = new System.Windows.Forms.Button();
            this.groupStages = new System.Windows.Forms.GroupBox();
            this.dgvStages = new System.Windows.Forms.DataGridView();
            this.panelStageEdit = new System.Windows.Forms.Panel();
            this.lblStageNumber = new System.Windows.Forms.Label();
            this.numStageNumber = new System.Windows.Forms.NumericUpDown();
            this.lblStageDate = new System.Windows.Forms.Label();
            this.dtpStageDate = new System.Windows.Forms.DateTimePicker();
            this.lblStageName = new System.Windows.Forms.Label();
            this.txtStageName = new System.Windows.Forms.TextBox();
            this.lblStageStatus = new System.Windows.Forms.Label();
            this.cbStageStatus = new System.Windows.Forms.ComboBox();
            this.lblStageDescription = new System.Windows.Forms.Label();
            this.txtStageDescription = new System.Windows.Forms.TextBox();
            this.btnNewStage = new System.Windows.Forms.Button();
            this.btnSaveStage = new System.Windows.Forms.Button();
            this.btnDeleteStage = new System.Windows.Forms.Button();
            this.groupItems = new System.Windows.Forms.GroupBox();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.panelItemEdit = new System.Windows.Forms.Panel();
            this.lblService = new System.Windows.Forms.Label();
            this.cbService = new System.Windows.Forms.ComboBox();
            this.lblTeeth = new System.Windows.Forms.Label();
            this.txtTeeth = new System.Windows.Forms.TextBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblUnitPrice = new System.Windows.Forms.Label();
            this.numUnitPrice = new System.Windows.Forms.NumericUpDown();
            this.lblItemTotal = new System.Windows.Forms.Label();
            this.btnNewItem = new System.Windows.Forms.Button();
            this.btnSaveItem = new System.Windows.Forms.Button();
            this.btnDeleteItem = new System.Windows.Forms.Button();
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblPatient = new System.Windows.Forms.Label();
            this.cbPatient = new System.Windows.Forms.ComboBox();
            this.lblStageTotal = new System.Windows.Forms.Label();
            this.lblPlanTotal = new System.Windows.Forms.Label();
            this.btnExport = new System.Windows.Forms.Button();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.tableMain.SuspendLayout();
            this.groupPlans.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlans)).BeginInit();
            this.panelPlanEdit.SuspendLayout();
            this.groupStages.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStages)).BeginInit();
            this.panelStageEdit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numStageNumber)).BeginInit();
            this.groupItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            this.panelItemEdit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUnitPrice)).BeginInit();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableMain
            // 
            this.tableMain.Controls.Add(this.groupPlans, 0, 0);
            this.tableMain.Controls.Add(this.groupStages, 0, 1);
            this.tableMain.Controls.Add(this.groupItems, 0, 2);
            this.tableMain.ColumnCount = 1;
            this.tableMain.RowCount = 3;
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableMain.Name = "tableMain";
            this.tableMain.TabIndex = 0;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 215F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // 
            // groupPlans
            // 
            this.groupPlans.Controls.Add(this.dgvPlans);
            this.groupPlans.Controls.Add(this.panelPlanEdit);
            this.groupPlans.Text = "1. Плани лікування пацієнта";
            this.groupPlans.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.groupPlans.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupPlans.Padding = new System.Windows.Forms.Padding(8);
            this.groupPlans.Name = "groupPlans";
            this.groupPlans.TabIndex = 0;
            // 
            // dgvPlans
            // 
            this.dgvPlans.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPlans.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPlans.Name = "dgvPlans";
            this.dgvPlans.TabIndex = 0;
            this.dgvPlans.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPlans_CellClick);
            // 
            // panelPlanEdit
            // 
            this.panelPlanEdit.Controls.Add(this.lblPlanTitle);
            this.panelPlanEdit.Controls.Add(this.txtPlanTitle);
            this.panelPlanEdit.Controls.Add(this.lblPlanDoctor);
            this.panelPlanEdit.Controls.Add(this.cbPlanDoctor);
            this.panelPlanEdit.Controls.Add(this.lblPlanStatus);
            this.panelPlanEdit.Controls.Add(this.cbPlanStatus);
            this.panelPlanEdit.Controls.Add(this.btnNewPlan);
            this.panelPlanEdit.Controls.Add(this.btnSavePlan);
            this.panelPlanEdit.Controls.Add(this.btnDeletePlan);
            this.panelPlanEdit.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelPlanEdit.Size = new System.Drawing.Size(470, 150);
            this.panelPlanEdit.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.panelPlanEdit.Name = "panelPlanEdit";
            this.panelPlanEdit.TabIndex = 1;
            // 
            // lblPlanTitle
            // 
            this.lblPlanTitle.AutoSize = true;
            this.lblPlanTitle.Location = new System.Drawing.Point(10, 8);
            this.lblPlanTitle.Text = "Назва плану *";
            this.lblPlanTitle.Name = "lblPlanTitle";
            this.lblPlanTitle.TabIndex = 0;
            // 
            // txtPlanTitle
            // 
            this.txtPlanTitle.Location = new System.Drawing.Point(120, 5);
            this.txtPlanTitle.Size = new System.Drawing.Size(330, 25);
            this.txtPlanTitle.Name = "txtPlanTitle";
            this.txtPlanTitle.TabIndex = 1;
            // 
            // lblPlanDoctor
            // 
            this.lblPlanDoctor.AutoSize = true;
            this.lblPlanDoctor.Location = new System.Drawing.Point(10, 40);
            this.lblPlanDoctor.Text = "Лікар *";
            this.lblPlanDoctor.Name = "lblPlanDoctor";
            this.lblPlanDoctor.TabIndex = 2;
            // 
            // cbPlanDoctor
            // 
            this.cbPlanDoctor.Location = new System.Drawing.Point(120, 37);
            this.cbPlanDoctor.Size = new System.Drawing.Size(330, 25);
            this.cbPlanDoctor.FormattingEnabled = true;
            this.cbPlanDoctor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPlanDoctor.Name = "cbPlanDoctor";
            this.cbPlanDoctor.TabIndex = 3;
            // 
            // lblPlanStatus
            // 
            this.lblPlanStatus.AutoSize = true;
            this.lblPlanStatus.Location = new System.Drawing.Point(10, 72);
            this.lblPlanStatus.Text = "Статус";
            this.lblPlanStatus.Name = "lblPlanStatus";
            this.lblPlanStatus.TabIndex = 4;
            // 
            // cbPlanStatus
            // 
            this.cbPlanStatus.Location = new System.Drawing.Point(120, 69);
            this.cbPlanStatus.Size = new System.Drawing.Size(330, 25);
            this.cbPlanStatus.FormattingEnabled = true;
            this.cbPlanStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPlanStatus.Name = "cbPlanStatus";
            this.cbPlanStatus.TabIndex = 5;
            this.cbPlanStatus.Items.AddRange(new object[] {
            "Заплановано",
            "У процесі",
            "Виконано",
            "Скасовано"});
            // 
            // btnNewPlan
            // 
            this.btnNewPlan.Location = new System.Drawing.Point(10, 103);
            this.btnNewPlan.Size = new System.Drawing.Size(140, 32);
            this.btnNewPlan.Text = "Новий план";
            this.btnNewPlan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewPlan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNewPlan.UseVisualStyleBackColor = false;
            this.btnNewPlan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnNewPlan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnNewPlan.Name = "btnNewPlan";
            this.btnNewPlan.TabIndex = 6;
            this.btnNewPlan.Click += new System.EventHandler(this.btnNewPlan_Click);
            // 
            // btnSavePlan
            // 
            this.btnSavePlan.Location = new System.Drawing.Point(160, 103);
            this.btnSavePlan.Size = new System.Drawing.Size(140, 32);
            this.btnSavePlan.Text = "Зберегти план";
            this.btnSavePlan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSavePlan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSavePlan.UseVisualStyleBackColor = false;
            this.btnSavePlan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnSavePlan.ForeColor = System.Drawing.Color.White;
            this.btnSavePlan.Name = "btnSavePlan";
            this.btnSavePlan.TabIndex = 7;
            this.btnSavePlan.Click += new System.EventHandler(this.btnSavePlan_Click);
            // 
            // btnDeletePlan
            // 
            this.btnDeletePlan.Location = new System.Drawing.Point(310, 103);
            this.btnDeletePlan.Size = new System.Drawing.Size(140, 32);
            this.btnDeletePlan.Text = "Видалити план";
            this.btnDeletePlan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeletePlan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeletePlan.UseVisualStyleBackColor = false;
            this.btnDeletePlan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnDeletePlan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnDeletePlan.Name = "btnDeletePlan";
            this.btnDeletePlan.TabIndex = 8;
            this.btnDeletePlan.Click += new System.EventHandler(this.btnDeletePlan_Click);
            // 
            // groupStages
            // 
            this.groupStages.Controls.Add(this.dgvStages);
            this.groupStages.Controls.Add(this.panelStageEdit);
            this.groupStages.Text = "2. Етапи вибраного плану";
            this.groupStages.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.groupStages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupStages.Padding = new System.Windows.Forms.Padding(8);
            this.groupStages.Name = "groupStages";
            this.groupStages.TabIndex = 1;
            // 
            // dgvStages
            // 
            this.dgvStages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvStages.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStages.Name = "dgvStages";
            this.dgvStages.TabIndex = 0;
            this.dgvStages.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStages_CellClick);
            // 
            // panelStageEdit
            // 
            this.panelStageEdit.Controls.Add(this.lblStageNumber);
            this.panelStageEdit.Controls.Add(this.numStageNumber);
            this.panelStageEdit.Controls.Add(this.lblStageDate);
            this.panelStageEdit.Controls.Add(this.dtpStageDate);
            this.panelStageEdit.Controls.Add(this.lblStageName);
            this.panelStageEdit.Controls.Add(this.txtStageName);
            this.panelStageEdit.Controls.Add(this.lblStageStatus);
            this.panelStageEdit.Controls.Add(this.cbStageStatus);
            this.panelStageEdit.Controls.Add(this.lblStageDescription);
            this.panelStageEdit.Controls.Add(this.txtStageDescription);
            this.panelStageEdit.Controls.Add(this.btnNewStage);
            this.panelStageEdit.Controls.Add(this.btnSaveStage);
            this.panelStageEdit.Controls.Add(this.btnDeleteStage);
            this.panelStageEdit.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelStageEdit.Size = new System.Drawing.Size(470, 190);
            this.panelStageEdit.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.panelStageEdit.Name = "panelStageEdit";
            this.panelStageEdit.TabIndex = 1;
            // 
            // lblStageNumber
            // 
            this.lblStageNumber.AutoSize = true;
            this.lblStageNumber.Location = new System.Drawing.Point(10, 8);
            this.lblStageNumber.Text = "№ етапу *";
            this.lblStageNumber.Name = "lblStageNumber";
            this.lblStageNumber.TabIndex = 0;
            // 
            // numStageNumber
            // 
            this.numStageNumber.Location = new System.Drawing.Point(120, 5);
            this.numStageNumber.Size = new System.Drawing.Size(80, 25);
            this.numStageNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numStageNumber.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.numStageNumber.Maximum = new decimal(new int[] {50, 0, 0, 0});
            this.numStageNumber.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numStageNumber.Value = new decimal(new int[] {1, 0, 0, 0});
            this.numStageNumber.Name = "numStageNumber";
            this.numStageNumber.TabIndex = 1;
            // 
            // lblStageDate
            // 
            this.lblStageDate.AutoSize = true;
            this.lblStageDate.Location = new System.Drawing.Point(215, 8);
            this.lblStageDate.Text = "Дата";
            this.lblStageDate.Name = "lblStageDate";
            this.lblStageDate.TabIndex = 2;
            // 
            // dtpStageDate
            // 
            this.dtpStageDate.Location = new System.Drawing.Point(260, 5);
            this.dtpStageDate.Size = new System.Drawing.Size(190, 25);
            this.dtpStageDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStageDate.Name = "dtpStageDate";
            this.dtpStageDate.TabIndex = 3;
            // 
            // lblStageName
            // 
            this.lblStageName.AutoSize = true;
            this.lblStageName.Location = new System.Drawing.Point(10, 40);
            this.lblStageName.Text = "Назва етапу *";
            this.lblStageName.Name = "lblStageName";
            this.lblStageName.TabIndex = 4;
            // 
            // txtStageName
            // 
            this.txtStageName.Location = new System.Drawing.Point(120, 37);
            this.txtStageName.Size = new System.Drawing.Size(330, 25);
            this.txtStageName.Name = "txtStageName";
            this.txtStageName.TabIndex = 5;
            // 
            // lblStageStatus
            // 
            this.lblStageStatus.AutoSize = true;
            this.lblStageStatus.Location = new System.Drawing.Point(10, 72);
            this.lblStageStatus.Text = "Статус";
            this.lblStageStatus.Name = "lblStageStatus";
            this.lblStageStatus.TabIndex = 6;
            // 
            // cbStageStatus
            // 
            this.cbStageStatus.Location = new System.Drawing.Point(120, 69);
            this.cbStageStatus.Size = new System.Drawing.Size(330, 25);
            this.cbStageStatus.FormattingEnabled = true;
            this.cbStageStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStageStatus.Name = "cbStageStatus";
            this.cbStageStatus.TabIndex = 7;
            this.cbStageStatus.Items.AddRange(new object[] {
            "Заплановано",
            "У процесі",
            "Виконано",
            "Скасовано"});
            // 
            // lblStageDescription
            // 
            this.lblStageDescription.AutoSize = true;
            this.lblStageDescription.Location = new System.Drawing.Point(10, 104);
            this.lblStageDescription.Text = "Опис";
            this.lblStageDescription.Name = "lblStageDescription";
            this.lblStageDescription.TabIndex = 8;
            // 
            // txtStageDescription
            // 
            this.txtStageDescription.Location = new System.Drawing.Point(120, 101);
            this.txtStageDescription.Size = new System.Drawing.Size(330, 40);
            this.txtStageDescription.Multiline = true;
            this.txtStageDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtStageDescription.Name = "txtStageDescription";
            this.txtStageDescription.TabIndex = 9;
            // 
            // btnNewStage
            // 
            this.btnNewStage.Location = new System.Drawing.Point(10, 148);
            this.btnNewStage.Size = new System.Drawing.Size(140, 32);
            this.btnNewStage.Text = "Новий етап";
            this.btnNewStage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewStage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNewStage.UseVisualStyleBackColor = false;
            this.btnNewStage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnNewStage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnNewStage.Name = "btnNewStage";
            this.btnNewStage.TabIndex = 10;
            this.btnNewStage.Click += new System.EventHandler(this.btnNewStage_Click);
            // 
            // btnSaveStage
            // 
            this.btnSaveStage.Location = new System.Drawing.Point(160, 148);
            this.btnSaveStage.Size = new System.Drawing.Size(140, 32);
            this.btnSaveStage.Text = "Зберегти етап";
            this.btnSaveStage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveStage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveStage.UseVisualStyleBackColor = false;
            this.btnSaveStage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnSaveStage.ForeColor = System.Drawing.Color.White;
            this.btnSaveStage.Name = "btnSaveStage";
            this.btnSaveStage.TabIndex = 11;
            this.btnSaveStage.Click += new System.EventHandler(this.btnSaveStage_Click);
            // 
            // btnDeleteStage
            // 
            this.btnDeleteStage.Location = new System.Drawing.Point(310, 148);
            this.btnDeleteStage.Size = new System.Drawing.Size(140, 32);
            this.btnDeleteStage.Text = "Видалити етап";
            this.btnDeleteStage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteStage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteStage.UseVisualStyleBackColor = false;
            this.btnDeleteStage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnDeleteStage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnDeleteStage.Name = "btnDeleteStage";
            this.btnDeleteStage.TabIndex = 12;
            this.btnDeleteStage.Click += new System.EventHandler(this.btnDeleteStage_Click);
            // 
            // groupItems
            // 
            this.groupItems.Controls.Add(this.dgvItems);
            this.groupItems.Controls.Add(this.panelItemEdit);
            this.groupItems.Text = "3. Послуги вибраного етапу";
            this.groupItems.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.groupItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupItems.Padding = new System.Windows.Forms.Padding(8);
            this.groupItems.Name = "groupItems";
            this.groupItems.TabIndex = 2;
            // 
            // dgvItems
            // 
            this.dgvItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.TabIndex = 0;
            this.dgvItems.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvItems_CellClick);
            // 
            // panelItemEdit
            // 
            this.panelItemEdit.Controls.Add(this.lblService);
            this.panelItemEdit.Controls.Add(this.cbService);
            this.panelItemEdit.Controls.Add(this.lblTeeth);
            this.panelItemEdit.Controls.Add(this.txtTeeth);
            this.panelItemEdit.Controls.Add(this.lblQuantity);
            this.panelItemEdit.Controls.Add(this.numQuantity);
            this.panelItemEdit.Controls.Add(this.lblUnitPrice);
            this.panelItemEdit.Controls.Add(this.numUnitPrice);
            this.panelItemEdit.Controls.Add(this.lblItemTotal);
            this.panelItemEdit.Controls.Add(this.btnNewItem);
            this.panelItemEdit.Controls.Add(this.btnSaveItem);
            this.panelItemEdit.Controls.Add(this.btnDeleteItem);
            this.panelItemEdit.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelItemEdit.Size = new System.Drawing.Size(470, 190);
            this.panelItemEdit.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.panelItemEdit.Name = "panelItemEdit";
            this.panelItemEdit.TabIndex = 1;
            // 
            // lblService
            // 
            this.lblService.AutoSize = true;
            this.lblService.Location = new System.Drawing.Point(10, 8);
            this.lblService.Text = "Послуга *";
            this.lblService.Name = "lblService";
            this.lblService.TabIndex = 0;
            // 
            // cbService
            // 
            this.cbService.Location = new System.Drawing.Point(120, 5);
            this.cbService.Size = new System.Drawing.Size(330, 25);
            this.cbService.FormattingEnabled = true;
            this.cbService.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbService.Name = "cbService";
            this.cbService.TabIndex = 1;
            this.cbService.SelectedIndexChanged += new System.EventHandler(this.cbService_SelectedIndexChanged);
            // 
            // lblTeeth
            // 
            this.lblTeeth.AutoSize = true;
            this.lblTeeth.Location = new System.Drawing.Point(10, 40);
            this.lblTeeth.Text = "Номери зубів";
            this.lblTeeth.Name = "lblTeeth";
            this.lblTeeth.TabIndex = 2;
            // 
            // txtTeeth
            // 
            this.txtTeeth.Location = new System.Drawing.Point(120, 37);
            this.txtTeeth.Size = new System.Drawing.Size(330, 25);
            this.txtTeeth.Name = "txtTeeth";
            this.txtTeeth.TabIndex = 3;
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(10, 72);
            this.lblQuantity.Text = "Кількість *";
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.TabIndex = 4;
            // 
            // numQuantity
            // 
            this.numQuantity.Location = new System.Drawing.Point(120, 69);
            this.numQuantity.Size = new System.Drawing.Size(80, 25);
            this.numQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numQuantity.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.numQuantity.Maximum = new decimal(new int[] {100, 0, 0, 0});
            this.numQuantity.Increment = new decimal(new int[] {1, 0, 0, 0});
            this.numQuantity.Value = new decimal(new int[] {1, 0, 0, 0});
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.TabIndex = 5;
            this.numQuantity.ValueChanged += new System.EventHandler(this.ItemValues_ValueChanged);
            // 
            // lblUnitPrice
            // 
            this.lblUnitPrice.AutoSize = true;
            this.lblUnitPrice.Location = new System.Drawing.Point(215, 72);
            this.lblUnitPrice.Text = "Ціна, грн";
            this.lblUnitPrice.Name = "lblUnitPrice";
            this.lblUnitPrice.TabIndex = 6;
            // 
            // numUnitPrice
            // 
            this.numUnitPrice.Location = new System.Drawing.Point(300, 69);
            this.numUnitPrice.Size = new System.Drawing.Size(150, 25);
            this.numUnitPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numUnitPrice.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numUnitPrice.Maximum = new decimal(new int[] {1000000, 0, 0, 0});
            this.numUnitPrice.Increment = new decimal(new int[] {50, 0, 0, 0});
            this.numUnitPrice.DecimalPlaces = 2;
            this.numUnitPrice.ThousandsSeparator = true;
            this.numUnitPrice.Name = "numUnitPrice";
            this.numUnitPrice.TabIndex = 7;
            this.numUnitPrice.ValueChanged += new System.EventHandler(this.ItemValues_ValueChanged);
            // 
            // lblItemTotal
            // 
            this.lblItemTotal.AutoSize = true;
            this.lblItemTotal.Location = new System.Drawing.Point(10, 102);
            this.lblItemTotal.Text = "Вартість позиції: 0,00 грн";
            this.lblItemTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblItemTotal.Name = "lblItemTotal";
            this.lblItemTotal.TabIndex = 8;
            // 
            // btnNewItem
            // 
            this.btnNewItem.Location = new System.Drawing.Point(10, 132);
            this.btnNewItem.Size = new System.Drawing.Size(140, 32);
            this.btnNewItem.Text = "Нова позиція";
            this.btnNewItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNewItem.UseVisualStyleBackColor = false;
            this.btnNewItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnNewItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnNewItem.Name = "btnNewItem";
            this.btnNewItem.TabIndex = 9;
            this.btnNewItem.Click += new System.EventHandler(this.btnNewItem_Click);
            // 
            // btnSaveItem
            // 
            this.btnSaveItem.Location = new System.Drawing.Point(160, 132);
            this.btnSaveItem.Size = new System.Drawing.Size(140, 32);
            this.btnSaveItem.Text = "Зберегти позицію";
            this.btnSaveItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveItem.UseVisualStyleBackColor = false;
            this.btnSaveItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnSaveItem.ForeColor = System.Drawing.Color.White;
            this.btnSaveItem.Name = "btnSaveItem";
            this.btnSaveItem.TabIndex = 10;
            this.btnSaveItem.Click += new System.EventHandler(this.btnSaveItem_Click);
            // 
            // btnDeleteItem
            // 
            this.btnDeleteItem.Location = new System.Drawing.Point(310, 132);
            this.btnDeleteItem.Size = new System.Drawing.Size(140, 32);
            this.btnDeleteItem.Text = "Видалити позицію";
            this.btnDeleteItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteItem.UseVisualStyleBackColor = false;
            this.btnDeleteItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnDeleteItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnDeleteItem.Name = "btnDeleteItem";
            this.btnDeleteItem.TabIndex = 11;
            this.btnDeleteItem.Click += new System.EventHandler(this.btnDeleteItem_Click);
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.lblPatient);
            this.panelTop.Controls.Add(this.cbPatient);
            this.panelTop.Controls.Add(this.lblStageTotal);
            this.panelTop.Controls.Add(this.lblPlanTotal);
            this.panelTop.Controls.Add(this.btnExport);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Size = new System.Drawing.Size(1030, 55);
            this.panelTop.Name = "panelTop";
            this.panelTop.TabIndex = 1;
            // 
            // lblPatient
            // 
            this.lblPatient.AutoSize = true;
            this.lblPatient.Location = new System.Drawing.Point(0, 16);
            this.lblPatient.Text = "Пацієнт:";
            this.lblPatient.Name = "lblPatient";
            this.lblPatient.TabIndex = 0;
            // 
            // cbPatient
            // 
            this.cbPatient.Location = new System.Drawing.Point(70, 12);
            this.cbPatient.Size = new System.Drawing.Size(320, 25);
            this.cbPatient.FormattingEnabled = true;
            this.cbPatient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPatient.Name = "cbPatient";
            this.cbPatient.TabIndex = 1;
            this.cbPatient.SelectedIndexChanged += new System.EventHandler(this.cbPatient_SelectedIndexChanged);
            // 
            // lblStageTotal
            // 
            this.lblStageTotal.AutoSize = true;
            this.lblStageTotal.Location = new System.Drawing.Point(410, 6);
            this.lblStageTotal.Text = "Вартість етапу: 0,00 грн";
            this.lblStageTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.lblStageTotal.Name = "lblStageTotal";
            this.lblStageTotal.TabIndex = 2;
            // 
            // lblPlanTotal
            // 
            this.lblPlanTotal.AutoSize = true;
            this.lblPlanTotal.Location = new System.Drawing.Point(410, 28);
            this.lblPlanTotal.Text = "Загальна вартість плану: 0,00 грн";
            this.lblPlanTotal.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblPlanTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.lblPlanTotal.Name = "lblPlanTotal";
            this.lblPlanTotal.TabIndex = 3;
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(820, 8);
            this.btnExport.Size = new System.Drawing.Size(200, 36);
            this.btnExport.Text = "Експортувати в Excel";
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExport.Name = "btnExport";
            this.btnExport.TabIndex = 4;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // saveFileDialog
            // 
            this.saveFileDialog.DefaultExt = "xlsx";
            this.saveFileDialog.Filter = "Книга Excel (*.xlsx)|*.xlsx";
            this.saveFileDialog.Title = "Збереження кошторису";
            // 
            // TreatmentPlanForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1050, 690);
            this.Controls.Add(this.tableMain);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Name = "TreatmentPlanForm";
            this.Text = "План лікування";
            this.Load += new System.EventHandler(this.TreatmentPlanForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlans)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStages)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStageNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numUnitPrice)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelItemEdit.ResumeLayout(false);
            this.panelItemEdit.PerformLayout();
            this.groupItems.ResumeLayout(false);
            this.groupItems.PerformLayout();
            this.panelStageEdit.ResumeLayout(false);
            this.panelStageEdit.PerformLayout();
            this.groupStages.ResumeLayout(false);
            this.groupStages.PerformLayout();
            this.panelPlanEdit.ResumeLayout(false);
            this.panelPlanEdit.PerformLayout();
            this.groupPlans.ResumeLayout(false);
            this.groupPlans.PerformLayout();
            this.tableMain.ResumeLayout(false);
            this.tableMain.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableMain;
        private System.Windows.Forms.GroupBox groupPlans;
        private System.Windows.Forms.DataGridView dgvPlans;
        private System.Windows.Forms.Panel panelPlanEdit;
        private System.Windows.Forms.Label lblPlanTitle;
        private System.Windows.Forms.TextBox txtPlanTitle;
        private System.Windows.Forms.Label lblPlanDoctor;
        private System.Windows.Forms.ComboBox cbPlanDoctor;
        private System.Windows.Forms.Label lblPlanStatus;
        private System.Windows.Forms.ComboBox cbPlanStatus;
        private System.Windows.Forms.Button btnNewPlan;
        private System.Windows.Forms.Button btnSavePlan;
        private System.Windows.Forms.Button btnDeletePlan;
        private System.Windows.Forms.GroupBox groupStages;
        private System.Windows.Forms.DataGridView dgvStages;
        private System.Windows.Forms.Panel panelStageEdit;
        private System.Windows.Forms.Label lblStageNumber;
        private System.Windows.Forms.NumericUpDown numStageNumber;
        private System.Windows.Forms.Label lblStageDate;
        private System.Windows.Forms.DateTimePicker dtpStageDate;
        private System.Windows.Forms.Label lblStageName;
        private System.Windows.Forms.TextBox txtStageName;
        private System.Windows.Forms.Label lblStageStatus;
        private System.Windows.Forms.ComboBox cbStageStatus;
        private System.Windows.Forms.Label lblStageDescription;
        private System.Windows.Forms.TextBox txtStageDescription;
        private System.Windows.Forms.Button btnNewStage;
        private System.Windows.Forms.Button btnSaveStage;
        private System.Windows.Forms.Button btnDeleteStage;
        private System.Windows.Forms.GroupBox groupItems;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.Panel panelItemEdit;
        private System.Windows.Forms.Label lblService;
        private System.Windows.Forms.ComboBox cbService;
        private System.Windows.Forms.Label lblTeeth;
        private System.Windows.Forms.TextBox txtTeeth;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.Label lblUnitPrice;
        private System.Windows.Forms.NumericUpDown numUnitPrice;
        private System.Windows.Forms.Label lblItemTotal;
        private System.Windows.Forms.Button btnNewItem;
        private System.Windows.Forms.Button btnSaveItem;
        private System.Windows.Forms.Button btnDeleteItem;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblPatient;
        private System.Windows.Forms.ComboBox cbPatient;
        private System.Windows.Forms.Label lblStageTotal;
        private System.Windows.Forms.Label lblPlanTotal;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
    }
}
