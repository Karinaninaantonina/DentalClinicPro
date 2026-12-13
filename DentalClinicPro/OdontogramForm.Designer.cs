namespace DentalClinicPro
{
    partial class OdontogramForm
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
            this.panelChart = new System.Windows.Forms.Panel();
            this.lblUpper = new System.Windows.Forms.Label();
            this.lblQuadrant1 = new System.Windows.Forms.Label();
            this.lblQuadrant2 = new System.Windows.Forms.Label();
            this.panelTeeth = new System.Windows.Forms.Panel();
            this.panelMidLine = new System.Windows.Forms.Panel();
            this.panelJawLine = new System.Windows.Forms.Panel();
            this.lblQuadrant4 = new System.Windows.Forms.Label();
            this.lblQuadrant3 = new System.Windows.Forms.Label();
            this.lblLower = new System.Windows.Forms.Label();
            this.lblLegend = new System.Windows.Forms.Label();
            this.flowLegend = new System.Windows.Forms.FlowLayoutPanel();
            this.lblLegendHealthy = new System.Windows.Forms.Label();
            this.lblLegendCaries = new System.Windows.Forms.Label();
            this.lblLegendFilling = new System.Windows.Forms.Label();
            this.lblLegendImplant = new System.Windows.Forms.Label();
            this.lblLegendMissing = new System.Windows.Forms.Label();
            this.lblLegendNeedsTreatment = new System.Windows.Forms.Label();
            this.lblLegendNotExamined = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.panelRight = new System.Windows.Forms.Panel();
            this.groupTooth = new System.Windows.Forms.GroupBox();
            this.lblToothNumber = new System.Windows.Forms.Label();
            this.lblCurrentState = new System.Windows.Forms.Label();
            this.lblNewState = new System.Windows.Forms.Label();
            this.cbState = new System.Windows.Forms.ComboBox();
            this.lblToothNotes = new System.Windows.Forms.Label();
            this.txtToothNotes = new System.Windows.Forms.TextBox();
            this.btnSaveTooth = new System.Windows.Forms.Button();
            this.lblToothHistory = new System.Windows.Forms.Label();
            this.dgvToothHistory = new System.Windows.Forms.DataGridView();
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblPatient = new System.Windows.Forms.Label();
            this.cbPatient = new System.Windows.Forms.ComboBox();
            this.panelChart.SuspendLayout();
            this.panelTeeth.SuspendLayout();
            this.panelMidLine.SuspendLayout();
            this.panelJawLine.SuspendLayout();
            this.flowLegend.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.groupTooth.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvToothHistory)).BeginInit();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelChart
            // 
            this.panelChart.Controls.Add(this.lblUpper);
            this.panelChart.Controls.Add(this.lblQuadrant1);
            this.panelChart.Controls.Add(this.lblQuadrant2);
            this.panelChart.Controls.Add(this.panelTeeth);
            this.panelChart.Controls.Add(this.lblQuadrant4);
            this.panelChart.Controls.Add(this.lblQuadrant3);
            this.panelChart.Controls.Add(this.lblLower);
            this.panelChart.Controls.Add(this.lblLegend);
            this.panelChart.Controls.Add(this.flowLegend);
            this.panelChart.Controls.Add(this.lblHint);
            this.panelChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelChart.AutoScroll = true;
            this.panelChart.Name = "panelChart";
            this.panelChart.TabIndex = 0;
            // 
            // lblUpper
            // 
            this.lblUpper.AutoSize = true;
            this.lblUpper.Location = new System.Drawing.Point(10, 10);
            this.lblUpper.Text = "Верхня щелепа";
            this.lblUpper.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblUpper.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.lblUpper.Name = "lblUpper";
            this.lblUpper.TabIndex = 0;
            // 
            // lblQuadrant1
            // 
            this.lblQuadrant1.AutoSize = false;
            this.lblQuadrant1.Location = new System.Drawing.Point(10, 32);
            this.lblQuadrant1.Size = new System.Drawing.Size(340, 20);
            this.lblQuadrant1.Text = "Квадрант 1 (праворуч)";
            this.lblQuadrant1.ForeColor = System.Drawing.Color.Gray;
            this.lblQuadrant1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblQuadrant1.Name = "lblQuadrant1";
            this.lblQuadrant1.TabIndex = 1;
            // 
            // lblQuadrant2
            // 
            this.lblQuadrant2.AutoSize = false;
            this.lblQuadrant2.Location = new System.Drawing.Point(362, 32);
            this.lblQuadrant2.Size = new System.Drawing.Size(340, 20);
            this.lblQuadrant2.Text = "Квадрант 2 (ліворуч)";
            this.lblQuadrant2.ForeColor = System.Drawing.Color.Gray;
            this.lblQuadrant2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblQuadrant2.Name = "lblQuadrant2";
            this.lblQuadrant2.TabIndex = 2;
            // 
            // panelTeeth
            // 
            this.panelTeeth.Controls.Add(this.panelMidLine);
            this.panelTeeth.Controls.Add(this.panelJawLine);
            this.panelTeeth.Location = new System.Drawing.Point(10, 55);
            this.panelTeeth.Size = new System.Drawing.Size(708, 150);
            this.panelTeeth.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(247)))));
            this.panelTeeth.Name = "panelTeeth";
            this.panelTeeth.TabIndex = 3;
            // 
            // panelMidLine
            // 
            this.panelMidLine.Location = new System.Drawing.Point(353, 0);
            this.panelMidLine.Size = new System.Drawing.Size(2, 150);
            this.panelMidLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.panelMidLine.Name = "panelMidLine";
            this.panelMidLine.TabIndex = 0;
            // 
            // panelJawLine
            // 
            this.panelJawLine.Location = new System.Drawing.Point(0, 74);
            this.panelJawLine.Size = new System.Drawing.Size(708, 2);
            this.panelJawLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.panelJawLine.Name = "panelJawLine";
            this.panelJawLine.TabIndex = 1;
            // 
            // lblQuadrant4
            // 
            this.lblQuadrant4.AutoSize = false;
            this.lblQuadrant4.Location = new System.Drawing.Point(10, 210);
            this.lblQuadrant4.Size = new System.Drawing.Size(340, 20);
            this.lblQuadrant4.Text = "Квадрант 4 (праворуч)";
            this.lblQuadrant4.ForeColor = System.Drawing.Color.Gray;
            this.lblQuadrant4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblQuadrant4.Name = "lblQuadrant4";
            this.lblQuadrant4.TabIndex = 4;
            // 
            // lblQuadrant3
            // 
            this.lblQuadrant3.AutoSize = false;
            this.lblQuadrant3.Location = new System.Drawing.Point(362, 210);
            this.lblQuadrant3.Size = new System.Drawing.Size(340, 20);
            this.lblQuadrant3.Text = "Квадрант 3 (ліворуч)";
            this.lblQuadrant3.ForeColor = System.Drawing.Color.Gray;
            this.lblQuadrant3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblQuadrant3.Name = "lblQuadrant3";
            this.lblQuadrant3.TabIndex = 5;
            // 
            // lblLower
            // 
            this.lblLower.AutoSize = true;
            this.lblLower.Location = new System.Drawing.Point(10, 232);
            this.lblLower.Text = "Нижня щелепа";
            this.lblLower.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblLower.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.lblLower.Name = "lblLower";
            this.lblLower.TabIndex = 6;
            // 
            // lblLegend
            // 
            this.lblLegend.AutoSize = true;
            this.lblLegend.Location = new System.Drawing.Point(10, 275);
            this.lblLegend.Text = "Легенда кольорів:";
            this.lblLegend.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblLegend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.lblLegend.Name = "lblLegend";
            this.lblLegend.TabIndex = 7;
            // 
            // flowLegend
            // 
            this.flowLegend.Controls.Add(this.lblLegendHealthy);
            this.flowLegend.Controls.Add(this.lblLegendCaries);
            this.flowLegend.Controls.Add(this.lblLegendFilling);
            this.flowLegend.Controls.Add(this.lblLegendImplant);
            this.flowLegend.Controls.Add(this.lblLegendMissing);
            this.flowLegend.Controls.Add(this.lblLegendNeedsTreatment);
            this.flowLegend.Controls.Add(this.lblLegendNotExamined);
            this.flowLegend.Location = new System.Drawing.Point(10, 300);
            this.flowLegend.Size = new System.Drawing.Size(708, 80);
            this.flowLegend.Name = "flowLegend";
            this.flowLegend.TabIndex = 8;
            // 
            // lblLegendHealthy
            // 
            this.lblLegendHealthy.AutoSize = false;
            this.lblLegendHealthy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.lblLegendHealthy.ForeColor = System.Drawing.Color.White;
            this.lblLegendHealthy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblLegendHealthy.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            this.lblLegendHealthy.Size = new System.Drawing.Size(165, 30);
            this.lblLegendHealthy.Text = "Здоровий";
            this.lblLegendHealthy.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLegendHealthy.Name = "lblLegendHealthy";
            this.lblLegendHealthy.TabIndex = 0;
            // 
            // lblLegendCaries
            // 
            this.lblLegendCaries.AutoSize = false;
            this.lblLegendCaries.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(57)))), ((int)(((byte)(53)))));
            this.lblLegendCaries.ForeColor = System.Drawing.Color.White;
            this.lblLegendCaries.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblLegendCaries.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            this.lblLegendCaries.Size = new System.Drawing.Size(165, 30);
            this.lblLegendCaries.Text = "Карієс";
            this.lblLegendCaries.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLegendCaries.Name = "lblLegendCaries";
            this.lblLegendCaries.TabIndex = 1;
            // 
            // lblLegendFilling
            // 
            this.lblLegendFilling.AutoSize = false;
            this.lblLegendFilling.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(136)))), ((int)(((byte)(229)))));
            this.lblLegendFilling.ForeColor = System.Drawing.Color.White;
            this.lblLegendFilling.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblLegendFilling.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            this.lblLegendFilling.Size = new System.Drawing.Size(165, 30);
            this.lblLegendFilling.Text = "Пломба";
            this.lblLegendFilling.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLegendFilling.Name = "lblLegendFilling";
            this.lblLegendFilling.TabIndex = 2;
            // 
            // lblLegendImplant
            // 
            this.lblLegendImplant.AutoSize = false;
            this.lblLegendImplant.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(36)))), ((int)(((byte)(170)))));
            this.lblLegendImplant.ForeColor = System.Drawing.Color.White;
            this.lblLegendImplant.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblLegendImplant.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            this.lblLegendImplant.Size = new System.Drawing.Size(165, 30);
            this.lblLegendImplant.Text = "Імплант";
            this.lblLegendImplant.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLegendImplant.Name = "lblLegendImplant";
            this.lblLegendImplant.TabIndex = 3;
            // 
            // lblLegendMissing
            // 
            this.lblLegendMissing.AutoSize = false;
            this.lblLegendMissing.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.lblLegendMissing.ForeColor = System.Drawing.Color.White;
            this.lblLegendMissing.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblLegendMissing.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            this.lblLegendMissing.Size = new System.Drawing.Size(165, 30);
            this.lblLegendMissing.Text = "Відсутній";
            this.lblLegendMissing.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLegendMissing.Name = "lblLegendMissing";
            this.lblLegendMissing.TabIndex = 4;
            // 
            // lblLegendNeedsTreatment
            // 
            this.lblLegendNeedsTreatment.AutoSize = false;
            this.lblLegendNeedsTreatment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(216)))), ((int)(((byte)(53)))));
            this.lblLegendNeedsTreatment.ForeColor = System.Drawing.Color.Black;
            this.lblLegendNeedsTreatment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblLegendNeedsTreatment.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            this.lblLegendNeedsTreatment.Size = new System.Drawing.Size(165, 30);
            this.lblLegendNeedsTreatment.Text = "Потребує лікування";
            this.lblLegendNeedsTreatment.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLegendNeedsTreatment.Name = "lblLegendNeedsTreatment";
            this.lblLegendNeedsTreatment.TabIndex = 5;
            // 
            // lblLegendNotExamined
            // 
            this.lblLegendNotExamined.AutoSize = false;
            this.lblLegendNotExamined.BackColor = System.Drawing.Color.White;
            this.lblLegendNotExamined.ForeColor = System.Drawing.Color.Black;
            this.lblLegendNotExamined.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblLegendNotExamined.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            this.lblLegendNotExamined.Size = new System.Drawing.Size(165, 30);
            this.lblLegendNotExamined.Text = "Не обстежений";
            this.lblLegendNotExamined.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLegendNotExamined.Name = "lblLegendNotExamined";
            this.lblLegendNotExamined.TabIndex = 6;
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.Location = new System.Drawing.Point(10, 390);
            this.lblHint.Text = "Натисніть на зуб, щоб переглянути та змінити його стан.";
            this.lblHint.ForeColor = System.Drawing.Color.Gray;
            this.lblHint.Name = "lblHint";
            this.lblHint.TabIndex = 9;
            // 
            // panelRight
            // 
            this.panelRight.Controls.Add(this.groupTooth);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelRight.AutoScroll = true;
            this.panelRight.Size = new System.Drawing.Size(370, 600);
            this.panelRight.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.panelRight.Name = "panelRight";
            this.panelRight.TabIndex = 1;
            // 
            // groupTooth
            // 
            this.groupTooth.Controls.Add(this.lblToothNumber);
            this.groupTooth.Controls.Add(this.lblCurrentState);
            this.groupTooth.Controls.Add(this.lblNewState);
            this.groupTooth.Controls.Add(this.cbState);
            this.groupTooth.Controls.Add(this.lblToothNotes);
            this.groupTooth.Controls.Add(this.txtToothNotes);
            this.groupTooth.Controls.Add(this.btnSaveTooth);
            this.groupTooth.Controls.Add(this.lblToothHistory);
            this.groupTooth.Controls.Add(this.dgvToothHistory);
            this.groupTooth.Text = "Інформація про зуб";
            this.groupTooth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.groupTooth.Padding = new System.Windows.Forms.Padding(10);
            this.groupTooth.Location = new System.Drawing.Point(8, 0);
            this.groupTooth.Size = new System.Drawing.Size(340, 620);
            this.groupTooth.Name = "groupTooth";
            this.groupTooth.TabIndex = 0;
            // 
            // lblToothNumber
            // 
            this.lblToothNumber.AutoSize = false;
            this.lblToothNumber.Location = new System.Drawing.Point(15, 28);
            this.lblToothNumber.Size = new System.Drawing.Size(300, 32);
            this.lblToothNumber.Text = "Зуб не вибрано";
            this.lblToothNumber.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblToothNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.lblToothNumber.Name = "lblToothNumber";
            this.lblToothNumber.TabIndex = 0;
            // 
            // lblCurrentState
            // 
            this.lblCurrentState.AutoSize = true;
            this.lblCurrentState.Location = new System.Drawing.Point(15, 65);
            this.lblCurrentState.Text = "Поточний стан: —";
            this.lblCurrentState.Name = "lblCurrentState";
            this.lblCurrentState.TabIndex = 1;
            // 
            // lblNewState
            // 
            this.lblNewState.AutoSize = true;
            this.lblNewState.Location = new System.Drawing.Point(15, 98);
            this.lblNewState.Text = "Новий стан";
            this.lblNewState.Name = "lblNewState";
            this.lblNewState.TabIndex = 2;
            // 
            // cbState
            // 
            this.cbState.Location = new System.Drawing.Point(15, 120);
            this.cbState.Size = new System.Drawing.Size(305, 25);
            this.cbState.FormattingEnabled = true;
            this.cbState.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbState.Name = "cbState";
            this.cbState.TabIndex = 3;
            this.cbState.Items.AddRange(new object[] {
            "Здоровий",
            "Карієс",
            "Пломба",
            "Імплант",
            "Відсутній",
            "Потребує лікування",
            "Не обстежений"});
            // 
            // lblToothNotes
            // 
            this.lblToothNotes.AutoSize = true;
            this.lblToothNotes.Location = new System.Drawing.Point(15, 155);
            this.lblToothNotes.Text = "Примітки";
            this.lblToothNotes.Name = "lblToothNotes";
            this.lblToothNotes.TabIndex = 4;
            // 
            // txtToothNotes
            // 
            this.txtToothNotes.Location = new System.Drawing.Point(15, 177);
            this.txtToothNotes.Size = new System.Drawing.Size(305, 70);
            this.txtToothNotes.Multiline = true;
            this.txtToothNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtToothNotes.Name = "txtToothNotes";
            this.txtToothNotes.TabIndex = 5;
            // 
            // btnSaveTooth
            // 
            this.btnSaveTooth.Location = new System.Drawing.Point(15, 257);
            this.btnSaveTooth.Size = new System.Drawing.Size(305, 34);
            this.btnSaveTooth.Text = "Зберегти стан зуба";
            this.btnSaveTooth.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveTooth.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveTooth.UseVisualStyleBackColor = false;
            this.btnSaveTooth.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnSaveTooth.ForeColor = System.Drawing.Color.White;
            this.btnSaveTooth.Name = "btnSaveTooth";
            this.btnSaveTooth.TabIndex = 6;
            this.btnSaveTooth.Click += new System.EventHandler(this.btnSaveTooth_Click);
            // 
            // lblToothHistory
            // 
            this.lblToothHistory.AutoSize = true;
            this.lblToothHistory.Location = new System.Drawing.Point(15, 305);
            this.lblToothHistory.Text = "Історія лікування зуба";
            this.lblToothHistory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblToothHistory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.lblToothHistory.Name = "lblToothHistory";
            this.lblToothHistory.TabIndex = 7;
            // 
            // dgvToothHistory
            // 
            this.dgvToothHistory.Dock = System.Windows.Forms.DockStyle.None;
            this.dgvToothHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvToothHistory.Location = new System.Drawing.Point(15, 330);
            this.dgvToothHistory.Size = new System.Drawing.Size(305, 270);
            this.dgvToothHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvToothHistory.Name = "dgvToothHistory";
            this.dgvToothHistory.TabIndex = 8;
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.lblPatient);
            this.panelTop.Controls.Add(this.cbPatient);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Size = new System.Drawing.Size(1030, 55);
            this.panelTop.Name = "panelTop";
            this.panelTop.TabIndex = 2;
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
            this.cbPatient.Location = new System.Drawing.Point(75, 12);
            this.cbPatient.Size = new System.Drawing.Size(380, 25);
            this.cbPatient.FormattingEnabled = true;
            this.cbPatient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPatient.Name = "cbPatient";
            this.cbPatient.TabIndex = 1;
            this.cbPatient.SelectedIndexChanged += new System.EventHandler(this.cbPatient_SelectedIndexChanged);
            // 
            // OdontogramForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1050, 690);
            this.Controls.Add(this.panelChart);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Name = "OdontogramForm";
            this.Text = "Зубна формула";
            this.Load += new System.EventHandler(this.OdontogramForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvToothHistory)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.groupTooth.ResumeLayout(false);
            this.groupTooth.PerformLayout();
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            this.flowLegend.ResumeLayout(false);
            this.flowLegend.PerformLayout();
            this.panelJawLine.ResumeLayout(false);
            this.panelJawLine.PerformLayout();
            this.panelMidLine.ResumeLayout(false);
            this.panelMidLine.PerformLayout();
            this.panelTeeth.ResumeLayout(false);
            this.panelTeeth.PerformLayout();
            this.panelChart.ResumeLayout(false);
            this.panelChart.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelChart;
        private System.Windows.Forms.Label lblUpper;
        private System.Windows.Forms.Label lblQuadrant1;
        private System.Windows.Forms.Label lblQuadrant2;
        private System.Windows.Forms.Panel panelTeeth;
        private System.Windows.Forms.Panel panelMidLine;
        private System.Windows.Forms.Panel panelJawLine;
        private System.Windows.Forms.Label lblQuadrant4;
        private System.Windows.Forms.Label lblQuadrant3;
        private System.Windows.Forms.Label lblLower;
        private System.Windows.Forms.Label lblLegend;
        private System.Windows.Forms.FlowLayoutPanel flowLegend;
        private System.Windows.Forms.Label lblLegendHealthy;
        private System.Windows.Forms.Label lblLegendCaries;
        private System.Windows.Forms.Label lblLegendFilling;
        private System.Windows.Forms.Label lblLegendImplant;
        private System.Windows.Forms.Label lblLegendMissing;
        private System.Windows.Forms.Label lblLegendNeedsTreatment;
        private System.Windows.Forms.Label lblLegendNotExamined;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.GroupBox groupTooth;
        private System.Windows.Forms.Label lblToothNumber;
        private System.Windows.Forms.Label lblCurrentState;
        private System.Windows.Forms.Label lblNewState;
        private System.Windows.Forms.ComboBox cbState;
        private System.Windows.Forms.Label lblToothNotes;
        private System.Windows.Forms.TextBox txtToothNotes;
        private System.Windows.Forms.Button btnSaveTooth;
        private System.Windows.Forms.Label lblToothHistory;
        private System.Windows.Forms.DataGridView dgvToothHistory;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblPatient;
        private System.Windows.Forms.ComboBox cbPatient;
    }
}
