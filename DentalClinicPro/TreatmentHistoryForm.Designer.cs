namespace DentalClinicPro
{
    partial class TreatmentHistoryForm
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
            this.dgvHistory = new System.Windows.Forms.DataGridView();
            this.panelRight = new System.Windows.Forms.Panel();
            this.groupRecord = new System.Windows.Forms.GroupBox();
            this.lblPatient = new System.Windows.Forms.Label();
            this.cbPatient = new System.Windows.Forms.ComboBox();
            this.lblVisit = new System.Windows.Forms.Label();
            this.cbVisit = new System.Windows.Forms.ComboBox();
            this.lblDoctor = new System.Windows.Forms.Label();
            this.cbDoctor = new System.Windows.Forms.ComboBox();
            this.lblTooth = new System.Windows.Forms.Label();
            this.cbTooth = new System.Windows.Forms.ComboBox();
            this.lblProcedureDate = new System.Windows.Forms.Label();
            this.dtpProcedureDate = new System.Windows.Forms.DateTimePicker();
            this.lblService = new System.Windows.Forms.Label();
            this.cbService = new System.Windows.Forms.ComboBox();
            this.lblCost = new System.Windows.Forms.Label();
            this.numCost = new System.Windows.Forms.NumericUpDown();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblNewState = new System.Windows.Forms.Label();
            this.cbNewState = new System.Windows.Forms.ComboBox();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblFilterPatient = new System.Windows.Forms.Label();
            this.cbFilterPatient = new System.Windows.Forms.ComboBox();
            this.lblFilterTooth = new System.Windows.Forms.Label();
            this.cbFilterTooth = new System.Windows.Forms.ComboBox();
            this.chkFilterDates = new System.Windows.Forms.CheckBox();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnFilter = new System.Windows.Forms.Button();
            this.btnResetFilter = new System.Windows.Forms.Button();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
            this.panelRight.SuspendLayout();
            this.groupRecord.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCost)).BeginInit();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvHistory
            // 
            this.dgvHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistory.Name = "dgvHistory";
            this.dgvHistory.TabIndex = 0;
            this.dgvHistory.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHistory_CellClick);
            // 
            // panelRight
            // 
            this.panelRight.Controls.Add(this.groupRecord);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelRight.AutoScroll = true;
            this.panelRight.Size = new System.Drawing.Size(420, 600);
            this.panelRight.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.panelRight.Name = "panelRight";
            this.panelRight.TabIndex = 1;
            // 
            // groupRecord
            // 
            this.groupRecord.Controls.Add(this.lblPatient);
            this.groupRecord.Controls.Add(this.cbPatient);
            this.groupRecord.Controls.Add(this.lblVisit);
            this.groupRecord.Controls.Add(this.cbVisit);
            this.groupRecord.Controls.Add(this.lblDoctor);
            this.groupRecord.Controls.Add(this.cbDoctor);
            this.groupRecord.Controls.Add(this.lblTooth);
            this.groupRecord.Controls.Add(this.cbTooth);
            this.groupRecord.Controls.Add(this.lblProcedureDate);
            this.groupRecord.Controls.Add(this.dtpProcedureDate);
            this.groupRecord.Controls.Add(this.lblService);
            this.groupRecord.Controls.Add(this.cbService);
            this.groupRecord.Controls.Add(this.lblCost);
            this.groupRecord.Controls.Add(this.numCost);
            this.groupRecord.Controls.Add(this.lblDescription);
            this.groupRecord.Controls.Add(this.txtDescription);
            this.groupRecord.Controls.Add(this.lblNotes);
            this.groupRecord.Controls.Add(this.txtNotes);
            this.groupRecord.Controls.Add(this.lblNewState);
            this.groupRecord.Controls.Add(this.cbNewState);
            this.groupRecord.Controls.Add(this.btnNew);
            this.groupRecord.Controls.Add(this.btnSave);
            this.groupRecord.Text = "Запис про лікування";
            this.groupRecord.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.groupRecord.Padding = new System.Windows.Forms.Padding(10);
            this.groupRecord.Location = new System.Drawing.Point(8, 0);
            this.groupRecord.Size = new System.Drawing.Size(390, 650);
            this.groupRecord.Name = "groupRecord";
            this.groupRecord.TabIndex = 0;
            // 
            // lblPatient
            // 
            this.lblPatient.AutoSize = true;
            this.lblPatient.Location = new System.Drawing.Point(15, 28);
            this.lblPatient.Text = "Пацієнт *";
            this.lblPatient.Name = "lblPatient";
            this.lblPatient.TabIndex = 0;
            // 
            // cbPatient
            // 
            this.cbPatient.Location = new System.Drawing.Point(15, 50);
            this.cbPatient.Size = new System.Drawing.Size(355, 25);
            this.cbPatient.FormattingEnabled = true;
            this.cbPatient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPatient.Name = "cbPatient";
            this.cbPatient.TabIndex = 1;
            this.cbPatient.SelectedIndexChanged += new System.EventHandler(this.cbPatient_SelectedIndexChanged);
            // 
            // lblVisit
            // 
            this.lblVisit.AutoSize = true;
            this.lblVisit.Location = new System.Drawing.Point(15, 83);
            this.lblVisit.Text = "Візит *";
            this.lblVisit.Name = "lblVisit";
            this.lblVisit.TabIndex = 2;
            // 
            // cbVisit
            // 
            this.cbVisit.Location = new System.Drawing.Point(15, 105);
            this.cbVisit.Size = new System.Drawing.Size(355, 25);
            this.cbVisit.FormattingEnabled = true;
            this.cbVisit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbVisit.Name = "cbVisit";
            this.cbVisit.TabIndex = 3;
            // 
            // lblDoctor
            // 
            this.lblDoctor.AutoSize = true;
            this.lblDoctor.Location = new System.Drawing.Point(15, 138);
            this.lblDoctor.Text = "Лікар *";
            this.lblDoctor.Name = "lblDoctor";
            this.lblDoctor.TabIndex = 4;
            // 
            // cbDoctor
            // 
            this.cbDoctor.Location = new System.Drawing.Point(15, 160);
            this.cbDoctor.Size = new System.Drawing.Size(355, 25);
            this.cbDoctor.FormattingEnabled = true;
            this.cbDoctor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDoctor.Name = "cbDoctor";
            this.cbDoctor.TabIndex = 5;
            // 
            // lblTooth
            // 
            this.lblTooth.AutoSize = true;
            this.lblTooth.Location = new System.Drawing.Point(15, 193);
            this.lblTooth.Text = "Номер зуба *";
            this.lblTooth.Name = "lblTooth";
            this.lblTooth.TabIndex = 6;
            // 
            // cbTooth
            // 
            this.cbTooth.Location = new System.Drawing.Point(15, 215);
            this.cbTooth.Size = new System.Drawing.Size(120, 25);
            this.cbTooth.FormattingEnabled = true;
            this.cbTooth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTooth.Name = "cbTooth";
            this.cbTooth.TabIndex = 7;
            this.cbTooth.Items.AddRange(new object[] {
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "21",
            "22",
            "23",
            "24",
            "25",
            "26",
            "27",
            "28",
            "31",
            "32",
            "33",
            "34",
            "35",
            "36",
            "37",
            "38",
            "41",
            "42",
            "43",
            "44",
            "45",
            "46",
            "47",
            "48"});
            // 
            // lblProcedureDate
            // 
            this.lblProcedureDate.AutoSize = true;
            this.lblProcedureDate.Location = new System.Drawing.Point(150, 193);
            this.lblProcedureDate.Text = "Дата процедури *";
            this.lblProcedureDate.Name = "lblProcedureDate";
            this.lblProcedureDate.TabIndex = 8;
            // 
            // dtpProcedureDate
            // 
            this.dtpProcedureDate.Location = new System.Drawing.Point(150, 215);
            this.dtpProcedureDate.Size = new System.Drawing.Size(220, 25);
            this.dtpProcedureDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpProcedureDate.Name = "dtpProcedureDate";
            this.dtpProcedureDate.TabIndex = 9;
            // 
            // lblService
            // 
            this.lblService.AutoSize = true;
            this.lblService.Location = new System.Drawing.Point(15, 248);
            this.lblService.Text = "Послуга *";
            this.lblService.Name = "lblService";
            this.lblService.TabIndex = 10;
            // 
            // cbService
            // 
            this.cbService.Location = new System.Drawing.Point(15, 270);
            this.cbService.Size = new System.Drawing.Size(355, 25);
            this.cbService.FormattingEnabled = true;
            this.cbService.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbService.Name = "cbService";
            this.cbService.TabIndex = 11;
            this.cbService.SelectedIndexChanged += new System.EventHandler(this.cbService_SelectedIndexChanged);
            // 
            // lblCost
            // 
            this.lblCost.AutoSize = true;
            this.lblCost.Location = new System.Drawing.Point(15, 303);
            this.lblCost.Text = "Вартість, грн *";
            this.lblCost.Name = "lblCost";
            this.lblCost.TabIndex = 12;
            // 
            // numCost
            // 
            this.numCost.Location = new System.Drawing.Point(15, 325);
            this.numCost.Size = new System.Drawing.Size(170, 25);
            this.numCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numCost.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.numCost.Maximum = new decimal(new int[] {1000000, 0, 0, 0});
            this.numCost.Increment = new decimal(new int[] {50, 0, 0, 0});
            this.numCost.DecimalPlaces = 2;
            this.numCost.ThousandsSeparator = true;
            this.numCost.Name = "numCost";
            this.numCost.TabIndex = 13;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(15, 358);
            this.lblDescription.Text = "Опис лікування";
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.TabIndex = 14;
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(15, 380);
            this.txtDescription.Size = new System.Drawing.Size(355, 60);
            this.txtDescription.Multiline = true;
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.TabIndex = 15;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new System.Drawing.Point(15, 445);
            this.lblNotes.Text = "Примітки";
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.TabIndex = 16;
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(15, 467);
            this.txtNotes.Size = new System.Drawing.Size(355, 45);
            this.txtNotes.Multiline = true;
            this.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.TabIndex = 17;
            // 
            // lblNewState
            // 
            this.lblNewState.AutoSize = true;
            this.lblNewState.Location = new System.Drawing.Point(15, 517);
            this.lblNewState.Text = "Оновити стан зуба після процедури";
            this.lblNewState.Name = "lblNewState";
            this.lblNewState.TabIndex = 18;
            // 
            // cbNewState
            // 
            this.cbNewState.Location = new System.Drawing.Point(15, 539);
            this.cbNewState.Size = new System.Drawing.Size(355, 25);
            this.cbNewState.FormattingEnabled = true;
            this.cbNewState.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbNewState.Name = "cbNewState";
            this.cbNewState.TabIndex = 19;
            this.cbNewState.Items.AddRange(new object[] {
            "Не змінювати",
            "Здоровий",
            "Карієс",
            "Пломба",
            "Імплант",
            "Відсутній",
            "Потребує лікування",
            "Не обстежений"});
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(15, 585);
            this.btnNew.Size = new System.Drawing.Size(170, 34);
            this.btnNew.Text = "Новий запис";
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnNew.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnNew.Name = "btnNew";
            this.btnNew.TabIndex = 20;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(200, 585);
            this.btnSave.Size = new System.Drawing.Size(170, 34);
            this.btnSave.Text = "Зберегти";
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Name = "btnSave";
            this.btnSave.TabIndex = 21;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.lblFilterPatient);
            this.panelTop.Controls.Add(this.cbFilterPatient);
            this.panelTop.Controls.Add(this.lblFilterTooth);
            this.panelTop.Controls.Add(this.cbFilterTooth);
            this.panelTop.Controls.Add(this.chkFilterDates);
            this.panelTop.Controls.Add(this.dtpFrom);
            this.panelTop.Controls.Add(this.lblTo);
            this.panelTop.Controls.Add(this.dtpTo);
            this.panelTop.Controls.Add(this.btnFilter);
            this.panelTop.Controls.Add(this.btnResetFilter);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Size = new System.Drawing.Size(1030, 90);
            this.panelTop.Name = "panelTop";
            this.panelTop.TabIndex = 2;
            // 
            // lblFilterPatient
            // 
            this.lblFilterPatient.AutoSize = true;
            this.lblFilterPatient.Location = new System.Drawing.Point(0, 12);
            this.lblFilterPatient.Text = "Пацієнт:";
            this.lblFilterPatient.Name = "lblFilterPatient";
            this.lblFilterPatient.TabIndex = 0;
            // 
            // cbFilterPatient
            // 
            this.cbFilterPatient.Location = new System.Drawing.Point(70, 8);
            this.cbFilterPatient.Size = new System.Drawing.Size(300, 25);
            this.cbFilterPatient.FormattingEnabled = true;
            this.cbFilterPatient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterPatient.Name = "cbFilterPatient";
            this.cbFilterPatient.TabIndex = 1;
            // 
            // lblFilterTooth
            // 
            this.lblFilterTooth.AutoSize = true;
            this.lblFilterTooth.Location = new System.Drawing.Point(390, 12);
            this.lblFilterTooth.Text = "Зуб:";
            this.lblFilterTooth.Name = "lblFilterTooth";
            this.lblFilterTooth.TabIndex = 2;
            // 
            // cbFilterTooth
            // 
            this.cbFilterTooth.Location = new System.Drawing.Point(430, 8);
            this.cbFilterTooth.Size = new System.Drawing.Size(90, 25);
            this.cbFilterTooth.FormattingEnabled = true;
            this.cbFilterTooth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterTooth.Name = "cbFilterTooth";
            this.cbFilterTooth.TabIndex = 3;
            this.cbFilterTooth.Items.AddRange(new object[] {
            "Усі",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "21",
            "22",
            "23",
            "24",
            "25",
            "26",
            "27",
            "28",
            "31",
            "32",
            "33",
            "34",
            "35",
            "36",
            "37",
            "38",
            "41",
            "42",
            "43",
            "44",
            "45",
            "46",
            "47",
            "48"});
            // 
            // chkFilterDates
            // 
            this.chkFilterDates.AutoSize = true;
            this.chkFilterDates.Location = new System.Drawing.Point(0, 52);
            this.chkFilterDates.Text = "Період з";
            this.chkFilterDates.UseVisualStyleBackColor = true;
            this.chkFilterDates.Name = "chkFilterDates";
            this.chkFilterDates.TabIndex = 4;
            // 
            // dtpFrom
            // 
            this.dtpFrom.Location = new System.Drawing.Point(90, 50);
            this.dtpFrom.Size = new System.Drawing.Size(130, 25);
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.TabIndex = 5;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(230, 53);
            this.lblTo.Text = "по";
            this.lblTo.Name = "lblTo";
            this.lblTo.TabIndex = 6;
            // 
            // dtpTo
            // 
            this.dtpTo.Location = new System.Drawing.Point(260, 50);
            this.dtpTo.Size = new System.Drawing.Size(130, 25);
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.TabIndex = 7;
            // 
            // btnFilter
            // 
            this.btnFilter.Location = new System.Drawing.Point(410, 46);
            this.btnFilter.Size = new System.Drawing.Size(120, 34);
            this.btnFilter.Text = "Застосувати";
            this.btnFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFilter.UseVisualStyleBackColor = false;
            this.btnFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnFilter.ForeColor = System.Drawing.Color.White;
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.TabIndex = 8;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // btnResetFilter
            // 
            this.btnResetFilter.Location = new System.Drawing.Point(540, 46);
            this.btnResetFilter.Size = new System.Drawing.Size(120, 34);
            this.btnResetFilter.Text = "Скинути";
            this.btnResetFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetFilter.UseVisualStyleBackColor = false;
            this.btnResetFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnResetFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnResetFilter.Name = "btnResetFilter";
            this.btnResetFilter.TabIndex = 9;
            this.btnResetFilter.Click += new System.EventHandler(this.btnResetFilter_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // TreatmentHistoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1050, 690);
            this.Controls.Add(this.dgvHistory);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Name = "TreatmentHistoryForm";
            this.Text = "Історія лікування";
            this.Load += new System.EventHandler(this.TreatmentHistoryForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.groupRecord.ResumeLayout(false);
            this.groupRecord.PerformLayout();
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvHistory;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.GroupBox groupRecord;
        private System.Windows.Forms.Label lblPatient;
        private System.Windows.Forms.ComboBox cbPatient;
        private System.Windows.Forms.Label lblVisit;
        private System.Windows.Forms.ComboBox cbVisit;
        private System.Windows.Forms.Label lblDoctor;
        private System.Windows.Forms.ComboBox cbDoctor;
        private System.Windows.Forms.Label lblTooth;
        private System.Windows.Forms.ComboBox cbTooth;
        private System.Windows.Forms.Label lblProcedureDate;
        private System.Windows.Forms.DateTimePicker dtpProcedureDate;
        private System.Windows.Forms.Label lblService;
        private System.Windows.Forms.ComboBox cbService;
        private System.Windows.Forms.Label lblCost;
        private System.Windows.Forms.NumericUpDown numCost;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblNewState;
        private System.Windows.Forms.ComboBox cbNewState;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblFilterPatient;
        private System.Windows.Forms.ComboBox cbFilterPatient;
        private System.Windows.Forms.Label lblFilterTooth;
        private System.Windows.Forms.ComboBox cbFilterTooth;
        private System.Windows.Forms.CheckBox chkFilterDates;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Button btnResetFilter;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}
