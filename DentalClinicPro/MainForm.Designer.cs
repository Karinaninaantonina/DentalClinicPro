namespace DentalClinicPro
{
    partial class MainForm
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
            this.panelContent = new System.Windows.Forms.Panel();
            this.panelHome = new System.Windows.Forms.Panel();
            this.groupLowMaterials = new System.Windows.Forms.GroupBox();
            this.dgvLowMaterials = new System.Windows.Forms.DataGridView();
            this.tableCards = new System.Windows.Forms.TableLayoutPanel();
            this.panelCardPatients = new System.Windows.Forms.Panel();
            this.lblCardPatientsTitle = new System.Windows.Forms.Label();
            this.lblCardPatientsValue = new System.Windows.Forms.Label();
            this.panelCardToday = new System.Windows.Forms.Panel();
            this.lblCardTodayTitle = new System.Windows.Forms.Label();
            this.lblCardTodayValue = new System.Windows.Forms.Label();
            this.panelCardPlans = new System.Windows.Forms.Panel();
            this.lblCardPlansTitle = new System.Windows.Forms.Label();
            this.lblCardPlansValue = new System.Windows.Forms.Label();
            this.panelCardMaterials = new System.Windows.Forms.Panel();
            this.lblCardMaterialsTitle = new System.Windows.Forms.Label();
            this.lblCardMaterialsValue = new System.Windows.Forms.Label();
            this.panelSpacer = new System.Windows.Forms.Panel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.panelSide = new System.Windows.Forms.Panel();
            this.flowMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.btnHome = new System.Windows.Forms.Button();
            this.btnPatients = new System.Windows.Forms.Button();
            this.btnOdontogram = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            this.btnXRays = new System.Windows.Forms.Button();
            this.btnPlans = new System.Windows.Forms.Button();
            this.btnMaterials = new System.Windows.Forms.Button();
            this.btnServices = new System.Windows.Forms.Button();
            this.btnAppointments = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblAppName = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatusUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatusRole = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatusDb = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatusDate = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.menuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHome = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.menuLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.panelContent.SuspendLayout();
            this.panelHome.SuspendLayout();
            this.groupLowMaterials.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLowMaterials)).BeginInit();
            this.tableCards.SuspendLayout();
            this.panelCardPatients.SuspendLayout();
            this.panelCardToday.SuspendLayout();
            this.panelCardPlans.SuspendLayout();
            this.panelCardMaterials.SuspendLayout();
            this.panelSpacer.SuspendLayout();
            this.panelSide.SuspendLayout();
            this.flowMenu.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.menuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelContent
            // 
            this.panelContent.Controls.Add(this.panelHome);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.BackColor = System.Drawing.Color.White;
            this.panelContent.Name = "panelContent";
            this.panelContent.TabIndex = 0;
            // 
            // panelHome
            // 
            this.panelHome.Controls.Add(this.groupLowMaterials);
            this.panelHome.Controls.Add(this.tableCards);
            this.panelHome.Controls.Add(this.panelSpacer);
            this.panelHome.Controls.Add(this.lblWelcome);
            this.panelHome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelHome.Padding = new System.Windows.Forms.Padding(20);
            this.panelHome.BackColor = System.Drawing.Color.White;
            this.panelHome.Name = "panelHome";
            this.panelHome.TabIndex = 0;
            // 
            // groupLowMaterials
            // 
            this.groupLowMaterials.Controls.Add(this.dgvLowMaterials);
            this.groupLowMaterials.Text = "Матеріали, кількість яких закінчується";
            this.groupLowMaterials.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.groupLowMaterials.Padding = new System.Windows.Forms.Padding(10);
            this.groupLowMaterials.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupLowMaterials.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupLowMaterials.Name = "groupLowMaterials";
            this.groupLowMaterials.TabIndex = 0;
            // 
            // dgvLowMaterials
            // 
            this.dgvLowMaterials.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLowMaterials.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLowMaterials.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.dgvLowMaterials.Name = "dgvLowMaterials";
            this.dgvLowMaterials.TabIndex = 0;
            // 
            // tableCards
            // 
            this.tableCards.Controls.Add(this.panelCardPatients, 0, 0);
            this.tableCards.Controls.Add(this.panelCardToday, 1, 0);
            this.tableCards.Controls.Add(this.panelCardPlans, 2, 0);
            this.tableCards.Controls.Add(this.panelCardMaterials, 3, 0);
            this.tableCards.ColumnCount = 4;
            this.tableCards.RowCount = 1;
            this.tableCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableCards.Size = new System.Drawing.Size(1020, 130);
            this.tableCards.Name = "tableCards";
            this.tableCards.TabIndex = 1;
            this.tableCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // 
            // panelCardPatients
            // 
            this.panelCardPatients.Controls.Add(this.lblCardPatientsTitle);
            this.panelCardPatients.Controls.Add(this.lblCardPatientsValue);
            this.panelCardPatients.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.panelCardPatients.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCardPatients.Margin = new System.Windows.Forms.Padding(8);
            this.panelCardPatients.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCardPatients.Name = "panelCardPatients";
            this.panelCardPatients.TabIndex = 0;
            // 
            // lblCardPatientsTitle
            // 
            this.lblCardPatientsTitle.AutoSize = true;
            this.lblCardPatientsTitle.Location = new System.Drawing.Point(12, 12);
            this.lblCardPatientsTitle.Text = "Усього пацієнтів";
            this.lblCardPatientsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.lblCardPatientsTitle.Name = "lblCardPatientsTitle";
            this.lblCardPatientsTitle.TabIndex = 0;
            // 
            // lblCardPatientsValue
            // 
            this.lblCardPatientsValue.AutoSize = true;
            this.lblCardPatientsValue.Location = new System.Drawing.Point(10, 42);
            this.lblCardPatientsValue.Text = "0";
            this.lblCardPatientsValue.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCardPatientsValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.lblCardPatientsValue.Name = "lblCardPatientsValue";
            this.lblCardPatientsValue.TabIndex = 1;
            // 
            // panelCardToday
            // 
            this.panelCardToday.Controls.Add(this.lblCardTodayTitle);
            this.panelCardToday.Controls.Add(this.lblCardTodayValue);
            this.panelCardToday.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.panelCardToday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCardToday.Margin = new System.Windows.Forms.Padding(8);
            this.panelCardToday.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCardToday.Name = "panelCardToday";
            this.panelCardToday.TabIndex = 1;
            // 
            // lblCardTodayTitle
            // 
            this.lblCardTodayTitle.AutoSize = true;
            this.lblCardTodayTitle.Location = new System.Drawing.Point(12, 12);
            this.lblCardTodayTitle.Text = "Записів на сьогодні";
            this.lblCardTodayTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.lblCardTodayTitle.Name = "lblCardTodayTitle";
            this.lblCardTodayTitle.TabIndex = 0;
            // 
            // lblCardTodayValue
            // 
            this.lblCardTodayValue.AutoSize = true;
            this.lblCardTodayValue.Location = new System.Drawing.Point(10, 42);
            this.lblCardTodayValue.Text = "0";
            this.lblCardTodayValue.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCardTodayValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.lblCardTodayValue.Name = "lblCardTodayValue";
            this.lblCardTodayValue.TabIndex = 1;
            // 
            // panelCardPlans
            // 
            this.panelCardPlans.Controls.Add(this.lblCardPlansTitle);
            this.panelCardPlans.Controls.Add(this.lblCardPlansValue);
            this.panelCardPlans.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.panelCardPlans.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCardPlans.Margin = new System.Windows.Forms.Padding(8);
            this.panelCardPlans.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCardPlans.Name = "panelCardPlans";
            this.panelCardPlans.TabIndex = 2;
            // 
            // lblCardPlansTitle
            // 
            this.lblCardPlansTitle.AutoSize = true;
            this.lblCardPlansTitle.Location = new System.Drawing.Point(12, 12);
            this.lblCardPlansTitle.Text = "Активних планів лікування";
            this.lblCardPlansTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.lblCardPlansTitle.Name = "lblCardPlansTitle";
            this.lblCardPlansTitle.TabIndex = 0;
            // 
            // lblCardPlansValue
            // 
            this.lblCardPlansValue.AutoSize = true;
            this.lblCardPlansValue.Location = new System.Drawing.Point(10, 42);
            this.lblCardPlansValue.Text = "0";
            this.lblCardPlansValue.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCardPlansValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.lblCardPlansValue.Name = "lblCardPlansValue";
            this.lblCardPlansValue.TabIndex = 1;
            // 
            // panelCardMaterials
            // 
            this.panelCardMaterials.Controls.Add(this.lblCardMaterialsTitle);
            this.panelCardMaterials.Controls.Add(this.lblCardMaterialsValue);
            this.panelCardMaterials.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.panelCardMaterials.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCardMaterials.Margin = new System.Windows.Forms.Padding(8);
            this.panelCardMaterials.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCardMaterials.Name = "panelCardMaterials";
            this.panelCardMaterials.TabIndex = 3;
            // 
            // lblCardMaterialsTitle
            // 
            this.lblCardMaterialsTitle.AutoSize = true;
            this.lblCardMaterialsTitle.Location = new System.Drawing.Point(12, 12);
            this.lblCardMaterialsTitle.Text = "Матеріалів закінчується";
            this.lblCardMaterialsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.lblCardMaterialsTitle.Name = "lblCardMaterialsTitle";
            this.lblCardMaterialsTitle.TabIndex = 0;
            // 
            // lblCardMaterialsValue
            // 
            this.lblCardMaterialsValue.AutoSize = true;
            this.lblCardMaterialsValue.Location = new System.Drawing.Point(10, 42);
            this.lblCardMaterialsValue.Text = "0";
            this.lblCardMaterialsValue.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCardMaterialsValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.lblCardMaterialsValue.Name = "lblCardMaterialsValue";
            this.lblCardMaterialsValue.TabIndex = 1;
            // 
            // panelSpacer
            // 
            this.panelSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSpacer.Size = new System.Drawing.Size(1020, 10);
            this.panelSpacer.Name = "panelSpacer";
            this.panelSpacer.TabIndex = 2;
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = false;
            this.lblWelcome.Location = new System.Drawing.Point(0, 0);
            this.lblWelcome.Size = new System.Drawing.Size(1020, 45);
            this.lblWelcome.Text = "Вітаємо!";
            this.lblWelcome.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.TabIndex = 3;
            // 
            // panelSide
            // 
            this.panelSide.Controls.Add(this.flowMenu);
            this.panelSide.Controls.Add(this.lblAppName);
            this.panelSide.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSide.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.panelSide.Size = new System.Drawing.Size(230, 710);
            this.panelSide.Name = "panelSide";
            this.panelSide.TabIndex = 1;
            // 
            // flowMenu
            // 
            this.flowMenu.Controls.Add(this.btnHome);
            this.flowMenu.Controls.Add(this.btnPatients);
            this.flowMenu.Controls.Add(this.btnOdontogram);
            this.flowMenu.Controls.Add(this.btnHistory);
            this.flowMenu.Controls.Add(this.btnXRays);
            this.flowMenu.Controls.Add(this.btnPlans);
            this.flowMenu.Controls.Add(this.btnMaterials);
            this.flowMenu.Controls.Add(this.btnServices);
            this.flowMenu.Controls.Add(this.btnAppointments);
            this.flowMenu.Controls.Add(this.btnExit);
            this.flowMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowMenu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowMenu.WrapContents = false;
            this.flowMenu.Padding = new System.Windows.Forms.Padding(8, 10, 8, 10);
            this.flowMenu.Name = "flowMenu";
            this.flowMenu.TabIndex = 0;
            // 
            // btnHome
            // 
            this.btnHome.Location = new System.Drawing.Point(0, 0);
            this.btnHome.Size = new System.Drawing.Size(212, 44);
            this.btnHome.Text = "   Головна";
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnHome.ForeColor = System.Drawing.Color.White;
            this.btnHome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHome.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnHome.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnHome.Name = "btnHome";
            this.btnHome.TabIndex = 0;
            this.btnHome.FlatAppearance.BorderSize = 0;
            this.btnHome.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(90)))), ((int)(((byte)(150)))));
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // btnPatients
            // 
            this.btnPatients.Location = new System.Drawing.Point(0, 0);
            this.btnPatients.Size = new System.Drawing.Size(212, 44);
            this.btnPatients.Text = "   Пацієнти";
            this.btnPatients.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPatients.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPatients.UseVisualStyleBackColor = false;
            this.btnPatients.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnPatients.ForeColor = System.Drawing.Color.White;
            this.btnPatients.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPatients.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnPatients.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnPatients.Name = "btnPatients";
            this.btnPatients.TabIndex = 1;
            this.btnPatients.FlatAppearance.BorderSize = 0;
            this.btnPatients.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(90)))), ((int)(((byte)(150)))));
            this.btnPatients.Click += new System.EventHandler(this.btnPatients_Click);
            // 
            // btnOdontogram
            // 
            this.btnOdontogram.Location = new System.Drawing.Point(0, 0);
            this.btnOdontogram.Size = new System.Drawing.Size(212, 44);
            this.btnOdontogram.Text = "   Зубна формула";
            this.btnOdontogram.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdontogram.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOdontogram.UseVisualStyleBackColor = false;
            this.btnOdontogram.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnOdontogram.ForeColor = System.Drawing.Color.White;
            this.btnOdontogram.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOdontogram.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnOdontogram.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnOdontogram.Name = "btnOdontogram";
            this.btnOdontogram.TabIndex = 2;
            this.btnOdontogram.FlatAppearance.BorderSize = 0;
            this.btnOdontogram.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(90)))), ((int)(((byte)(150)))));
            this.btnOdontogram.Click += new System.EventHandler(this.btnOdontogram_Click);
            // 
            // btnHistory
            // 
            this.btnHistory.Location = new System.Drawing.Point(0, 0);
            this.btnHistory.Size = new System.Drawing.Size(212, 44);
            this.btnHistory.Text = "   Історія лікування";
            this.btnHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHistory.UseVisualStyleBackColor = false;
            this.btnHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnHistory.ForeColor = System.Drawing.Color.White;
            this.btnHistory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHistory.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnHistory.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.TabIndex = 3;
            this.btnHistory.FlatAppearance.BorderSize = 0;
            this.btnHistory.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(90)))), ((int)(((byte)(150)))));
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
            // 
            // btnXRays
            // 
            this.btnXRays.Location = new System.Drawing.Point(0, 0);
            this.btnXRays.Size = new System.Drawing.Size(212, 44);
            this.btnXRays.Text = "   Рентгенівські знімки";
            this.btnXRays.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXRays.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXRays.UseVisualStyleBackColor = false;
            this.btnXRays.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnXRays.ForeColor = System.Drawing.Color.White;
            this.btnXRays.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnXRays.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnXRays.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnXRays.Name = "btnXRays";
            this.btnXRays.TabIndex = 4;
            this.btnXRays.FlatAppearance.BorderSize = 0;
            this.btnXRays.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(90)))), ((int)(((byte)(150)))));
            this.btnXRays.Click += new System.EventHandler(this.btnXRays_Click);
            // 
            // btnPlans
            // 
            this.btnPlans.Location = new System.Drawing.Point(0, 0);
            this.btnPlans.Size = new System.Drawing.Size(212, 44);
            this.btnPlans.Text = "   План лікування";
            this.btnPlans.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlans.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPlans.UseVisualStyleBackColor = false;
            this.btnPlans.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnPlans.ForeColor = System.Drawing.Color.White;
            this.btnPlans.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPlans.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnPlans.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnPlans.Name = "btnPlans";
            this.btnPlans.TabIndex = 5;
            this.btnPlans.FlatAppearance.BorderSize = 0;
            this.btnPlans.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(90)))), ((int)(((byte)(150)))));
            this.btnPlans.Click += new System.EventHandler(this.btnPlans_Click);
            // 
            // btnMaterials
            // 
            this.btnMaterials.Location = new System.Drawing.Point(0, 0);
            this.btnMaterials.Size = new System.Drawing.Size(212, 44);
            this.btnMaterials.Text = "   Матеріали";
            this.btnMaterials.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMaterials.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMaterials.UseVisualStyleBackColor = false;
            this.btnMaterials.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnMaterials.ForeColor = System.Drawing.Color.White;
            this.btnMaterials.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMaterials.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnMaterials.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnMaterials.Name = "btnMaterials";
            this.btnMaterials.TabIndex = 6;
            this.btnMaterials.FlatAppearance.BorderSize = 0;
            this.btnMaterials.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(90)))), ((int)(((byte)(150)))));
            this.btnMaterials.Click += new System.EventHandler(this.btnMaterials_Click);
            // 
            // btnServices
            // 
            this.btnServices.Location = new System.Drawing.Point(0, 0);
            this.btnServices.Size = new System.Drawing.Size(212, 44);
            this.btnServices.Text = "   Послуги";
            this.btnServices.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnServices.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnServices.UseVisualStyleBackColor = false;
            this.btnServices.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnServices.ForeColor = System.Drawing.Color.White;
            this.btnServices.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnServices.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnServices.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnServices.Name = "btnServices";
            this.btnServices.TabIndex = 7;
            this.btnServices.FlatAppearance.BorderSize = 0;
            this.btnServices.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(90)))), ((int)(((byte)(150)))));
            this.btnServices.Click += new System.EventHandler(this.btnServices_Click);
            // 
            // btnAppointments
            // 
            this.btnAppointments.Location = new System.Drawing.Point(0, 0);
            this.btnAppointments.Size = new System.Drawing.Size(212, 44);
            this.btnAppointments.Text = "   Запис на прийом";
            this.btnAppointments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAppointments.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAppointments.UseVisualStyleBackColor = false;
            this.btnAppointments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnAppointments.ForeColor = System.Drawing.Color.White;
            this.btnAppointments.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAppointments.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnAppointments.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnAppointments.Name = "btnAppointments";
            this.btnAppointments.TabIndex = 8;
            this.btnAppointments.FlatAppearance.BorderSize = 0;
            this.btnAppointments.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(90)))), ((int)(((byte)(150)))));
            this.btnAppointments.Click += new System.EventHandler(this.btnAppointments_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(0, 0);
            this.btnExit.Size = new System.Drawing.Size(212, 44);
            this.btnExit.Text = "   Вихід";
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExit.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnExit.Name = "btnExit";
            this.btnExit.TabIndex = 9;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(90)))), ((int)(((byte)(150)))));
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // lblAppName
            // 
            this.lblAppName.AutoSize = false;
            this.lblAppName.Location = new System.Drawing.Point(0, 0);
            this.lblAppName.Size = new System.Drawing.Size(230, 70);
            this.lblAppName.Text = "Dental Clinic Pro";
            this.lblAppName.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblAppName.ForeColor = System.Drawing.Color.White;
            this.lblAppName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.TabIndex = 1;
            // 
            // statusStrip
            // 
            this.statusStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(247)))));
            this.statusStrip.Location = new System.Drawing.Point(0, 756);
            this.statusStrip.Size = new System.Drawing.Size(1280, 24);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.TabIndex = 2;
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatusUser,
            this.lblStatusRole,
            this.lblStatusDb,
            this.lblStatusDate});
            // 
            // lblStatusUser
            // 
            this.lblStatusUser.Name = "lblStatusUser";
            this.lblStatusUser.Text = "Користувач:";
            // 
            // lblStatusRole
            // 
            this.lblStatusRole.Name = "lblStatusRole";
            this.lblStatusRole.Text = "Роль:";
            // 
            // lblStatusDb
            // 
            this.lblStatusDb.Name = "lblStatusDb";
            this.lblStatusDb.Spring = true;
            this.lblStatusDb.Text = "База даних:";
            // 
            // lblStatusDate
            // 
            this.lblStatusDate.Name = "lblStatusDate";
            this.lblStatusDate.Text = "Дата";
            // 
            // menuStrip
            // 
            this.menuStrip.BackColor = System.Drawing.Color.White;
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Size = new System.Drawing.Size(1280, 28);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.TabIndex = 3;
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFile,
            this.menuHelp});
            // 
            // menuFile
            // 
            this.menuFile.Name = "menuFile";
            this.menuFile.Text = "Файл";
            this.menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuHome,
            this.menuSeparator,
            this.menuLogout,
            this.menuExit});
            // 
            // menuHome
            // 
            this.menuHome.Name = "menuHome";
            this.menuHome.Text = "Головна сторінка";
            this.menuHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // menuSeparator
            // 
            this.menuSeparator.Name = "menuSeparator";
            // 
            // menuLogout
            // 
            this.menuLogout.Name = "menuLogout";
            this.menuLogout.Text = "Змінити користувача";
            this.menuLogout.Click += new System.EventHandler(this.menuLogout_Click);
            // 
            // menuExit
            // 
            this.menuExit.Name = "menuExit";
            this.menuExit.Text = "Вихід";
            this.menuExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // menuHelp
            // 
            this.menuHelp.Name = "menuHelp";
            this.menuHelp.Text = "Довідка";
            this.menuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuAbout});
            // 
            // menuAbout
            // 
            this.menuAbout.Name = "menuAbout";
            this.menuAbout.Text = "Про програму";
            this.menuAbout.Click += new System.EventHandler(this.menuAbout_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1280, 780);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelSide);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.MinimumSize = new System.Drawing.Size(1200, 760);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.MainMenuStrip = this.menuStrip;
            this.Name = "MainForm";
            this.Text = "Dental Clinic Pro — Інформаційна система стоматологічної клініки";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLowMaterials)).EndInit();
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.flowMenu.ResumeLayout(false);
            this.flowMenu.PerformLayout();
            this.panelSide.ResumeLayout(false);
            this.panelSide.PerformLayout();
            this.panelSpacer.ResumeLayout(false);
            this.panelSpacer.PerformLayout();
            this.panelCardMaterials.ResumeLayout(false);
            this.panelCardMaterials.PerformLayout();
            this.panelCardPlans.ResumeLayout(false);
            this.panelCardPlans.PerformLayout();
            this.panelCardToday.ResumeLayout(false);
            this.panelCardToday.PerformLayout();
            this.panelCardPatients.ResumeLayout(false);
            this.panelCardPatients.PerformLayout();
            this.tableCards.ResumeLayout(false);
            this.tableCards.PerformLayout();
            this.groupLowMaterials.ResumeLayout(false);
            this.groupLowMaterials.PerformLayout();
            this.panelHome.ResumeLayout(false);
            this.panelHome.PerformLayout();
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel panelHome;
        private System.Windows.Forms.GroupBox groupLowMaterials;
        private System.Windows.Forms.DataGridView dgvLowMaterials;
        private System.Windows.Forms.TableLayoutPanel tableCards;
        private System.Windows.Forms.Panel panelCardPatients;
        private System.Windows.Forms.Label lblCardPatientsTitle;
        private System.Windows.Forms.Label lblCardPatientsValue;
        private System.Windows.Forms.Panel panelCardToday;
        private System.Windows.Forms.Label lblCardTodayTitle;
        private System.Windows.Forms.Label lblCardTodayValue;
        private System.Windows.Forms.Panel panelCardPlans;
        private System.Windows.Forms.Label lblCardPlansTitle;
        private System.Windows.Forms.Label lblCardPlansValue;
        private System.Windows.Forms.Panel panelCardMaterials;
        private System.Windows.Forms.Label lblCardMaterialsTitle;
        private System.Windows.Forms.Label lblCardMaterialsValue;
        private System.Windows.Forms.Panel panelSpacer;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Panel panelSide;
        private System.Windows.Forms.FlowLayoutPanel flowMenu;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnPatients;
        private System.Windows.Forms.Button btnOdontogram;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Button btnXRays;
        private System.Windows.Forms.Button btnPlans;
        private System.Windows.Forms.Button btnMaterials;
        private System.Windows.Forms.Button btnServices;
        private System.Windows.Forms.Button btnAppointments;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusUser;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusRole;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusDb;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusDate;
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem menuFile;
        private System.Windows.Forms.ToolStripMenuItem menuHome;
        private System.Windows.Forms.ToolStripSeparator menuSeparator;
        private System.Windows.Forms.ToolStripMenuItem menuLogout;
        private System.Windows.Forms.ToolStripMenuItem menuExit;
        private System.Windows.Forms.ToolStripMenuItem menuHelp;
        private System.Windows.Forms.ToolStripMenuItem menuAbout;
    }
}
