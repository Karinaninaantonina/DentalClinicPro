namespace DentalClinicPro
{
    partial class AppointmentsForm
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
            this.dgvAppointments = new System.Windows.Forms.DataGridView();
            this.panelRight = new System.Windows.Forms.Panel();
            this.groupAppointment = new System.Windows.Forms.GroupBox();
            this.lblPatient = new System.Windows.Forms.Label();
            this.cbPatient = new System.Windows.Forms.ComboBox();
            this.lblDoctor = new System.Windows.Forms.Label();
            this.cbDoctor = new System.Windows.Forms.ComboBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblTime = new System.Windows.Forms.Label();
            this.dtpTime = new System.Windows.Forms.DateTimePicker();
            this.lblDuration = new System.Windows.Forms.Label();
            this.numDuration = new System.Windows.Forms.NumericUpDown();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cbStatus = new System.Windows.Forms.ComboBox();
            this.lblReason = new System.Windows.Forms.Label();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancelAppointment = new System.Windows.Forms.Button();
            this.lblOverlapInfo = new System.Windows.Forms.Label();
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblFilterDate = new System.Windows.Forms.Label();
            this.dtpFilterDate = new System.Windows.Forms.DateTimePicker();
            this.btnToday = new System.Windows.Forms.Button();
            this.btnPrevDay = new System.Windows.Forms.Button();
            this.btnNextDay = new System.Windows.Forms.Button();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).BeginInit();
            this.panelRight.SuspendLayout();
            this.groupAppointment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDuration)).BeginInit();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvAppointments
            // 
            this.dgvAppointments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAppointments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAppointments.Name = "dgvAppointments";
            this.dgvAppointments.TabIndex = 0;
            this.dgvAppointments.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAppointments_CellClick);
            this.dgvAppointments.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvAppointments_DataBindingComplete);
            // 
            // panelRight
            // 
            this.panelRight.Controls.Add(this.groupAppointment);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelRight.AutoScroll = true;
            this.panelRight.Size = new System.Drawing.Size(420, 600);
            this.panelRight.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.panelRight.Name = "panelRight";
            this.panelRight.TabIndex = 1;
            // 
            // groupAppointment
            // 
            this.groupAppointment.Controls.Add(this.lblPatient);
            this.groupAppointment.Controls.Add(this.cbPatient);
            this.groupAppointment.Controls.Add(this.lblDoctor);
            this.groupAppointment.Controls.Add(this.cbDoctor);
            this.groupAppointment.Controls.Add(this.lblDate);
            this.groupAppointment.Controls.Add(this.dtpDate);
            this.groupAppointment.Controls.Add(this.lblTime);
            this.groupAppointment.Controls.Add(this.dtpTime);
            this.groupAppointment.Controls.Add(this.lblDuration);
            this.groupAppointment.Controls.Add(this.numDuration);
            this.groupAppointment.Controls.Add(this.lblStatus);
            this.groupAppointment.Controls.Add(this.cbStatus);
            this.groupAppointment.Controls.Add(this.lblReason);
            this.groupAppointment.Controls.Add(this.txtReason);
            this.groupAppointment.Controls.Add(this.btnNew);
            this.groupAppointment.Controls.Add(this.btnSave);
            this.groupAppointment.Controls.Add(this.btnCancelAppointment);
            this.groupAppointment.Controls.Add(this.lblOverlapInfo);
            this.groupAppointment.Text = "Запис на прийом";
            this.groupAppointment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.groupAppointment.Padding = new System.Windows.Forms.Padding(10);
            this.groupAppointment.Location = new System.Drawing.Point(8, 0);
            this.groupAppointment.Size = new System.Drawing.Size(390, 560);
            this.groupAppointment.Name = "groupAppointment";
            this.groupAppointment.TabIndex = 0;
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
            // 
            // lblDoctor
            // 
            this.lblDoctor.AutoSize = true;
            this.lblDoctor.Location = new System.Drawing.Point(15, 83);
            this.lblDoctor.Text = "Лікар *";
            this.lblDoctor.Name = "lblDoctor";
            this.lblDoctor.TabIndex = 2;
            // 
            // cbDoctor
            // 
            this.cbDoctor.Location = new System.Drawing.Point(15, 105);
            this.cbDoctor.Size = new System.Drawing.Size(355, 25);
            this.cbDoctor.FormattingEnabled = true;
            this.cbDoctor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDoctor.Name = "cbDoctor";
            this.cbDoctor.TabIndex = 3;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(15, 138);
            this.lblDate.Text = "Дата *";
            this.lblDate.Name = "lblDate";
            this.lblDate.TabIndex = 4;
            // 
            // dtpDate
            // 
            this.dtpDate.Location = new System.Drawing.Point(15, 160);
            this.dtpDate.Size = new System.Drawing.Size(160, 25);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.TabIndex = 5;
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Location = new System.Drawing.Point(195, 138);
            this.lblTime.Text = "Час початку *";
            this.lblTime.Name = "lblTime";
            this.lblTime.TabIndex = 6;
            // 
            // dtpTime
            // 
            this.dtpTime.Location = new System.Drawing.Point(195, 160);
            this.dtpTime.Size = new System.Drawing.Size(175, 25);
            this.dtpTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTime.ShowUpDown = true;
            this.dtpTime.CustomFormat = "HH:mm";
            this.dtpTime.Name = "dtpTime";
            this.dtpTime.TabIndex = 7;
            // 
            // lblDuration
            // 
            this.lblDuration.AutoSize = true;
            this.lblDuration.Location = new System.Drawing.Point(15, 193);
            this.lblDuration.Text = "Тривалість, хв *";
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.TabIndex = 8;
            // 
            // numDuration
            // 
            this.numDuration.Location = new System.Drawing.Point(15, 215);
            this.numDuration.Size = new System.Drawing.Size(160, 25);
            this.numDuration.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numDuration.Minimum = new decimal(new int[] {15, 0, 0, 0});
            this.numDuration.Maximum = new decimal(new int[] {240, 0, 0, 0});
            this.numDuration.Increment = new decimal(new int[] {15, 0, 0, 0});
            this.numDuration.Value = new decimal(new int[] {30, 0, 0, 0});
            this.numDuration.Name = "numDuration";
            this.numDuration.TabIndex = 9;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(195, 193);
            this.lblStatus.Text = "Статус";
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.TabIndex = 10;
            // 
            // cbStatus
            // 
            this.cbStatus.Location = new System.Drawing.Point(195, 215);
            this.cbStatus.Size = new System.Drawing.Size(175, 25);
            this.cbStatus.FormattingEnabled = true;
            this.cbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.TabIndex = 11;
            this.cbStatus.Items.AddRange(new object[] {
            "Заплановано",
            "Завершено",
            "Скасовано"});
            // 
            // lblReason
            // 
            this.lblReason.AutoSize = true;
            this.lblReason.Location = new System.Drawing.Point(15, 248);
            this.lblReason.Text = "Причина звернення";
            this.lblReason.Name = "lblReason";
            this.lblReason.TabIndex = 12;
            // 
            // txtReason
            // 
            this.txtReason.Location = new System.Drawing.Point(15, 270);
            this.txtReason.Size = new System.Drawing.Size(355, 80);
            this.txtReason.Multiline = true;
            this.txtReason.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReason.Name = "txtReason";
            this.txtReason.TabIndex = 13;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(15, 370);
            this.btnNew.Size = new System.Drawing.Size(170, 34);
            this.btnNew.Text = "Новий запис";
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnNew.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnNew.Name = "btnNew";
            this.btnNew.TabIndex = 14;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(200, 370);
            this.btnSave.Size = new System.Drawing.Size(170, 34);
            this.btnSave.Text = "Зберегти";
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Name = "btnSave";
            this.btnSave.TabIndex = 15;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancelAppointment
            // 
            this.btnCancelAppointment.Location = new System.Drawing.Point(15, 414);
            this.btnCancelAppointment.Size = new System.Drawing.Size(355, 34);
            this.btnCancelAppointment.Text = "Скасувати прийом";
            this.btnCancelAppointment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelAppointment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelAppointment.UseVisualStyleBackColor = false;
            this.btnCancelAppointment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnCancelAppointment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnCancelAppointment.Name = "btnCancelAppointment";
            this.btnCancelAppointment.TabIndex = 16;
            this.btnCancelAppointment.Click += new System.EventHandler(this.btnCancelAppointment_Click);
            // 
            // lblOverlapInfo
            // 
            this.lblOverlapInfo.AutoSize = false;
            this.lblOverlapInfo.Location = new System.Drawing.Point(15, 460);
            this.lblOverlapInfo.Size = new System.Drawing.Size(355, 45);
            this.lblOverlapInfo.Text = "Програма не дозволяє записати до одного лікаря\r\nдва активні прийоми, що перетинаються в часі.";
            this.lblOverlapInfo.ForeColor = System.Drawing.Color.Gray;
            this.lblOverlapInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblOverlapInfo.Name = "lblOverlapInfo";
            this.lblOverlapInfo.TabIndex = 17;
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.lblFilterDate);
            this.panelTop.Controls.Add(this.dtpFilterDate);
            this.panelTop.Controls.Add(this.btnToday);
            this.panelTop.Controls.Add(this.btnPrevDay);
            this.panelTop.Controls.Add(this.btnNextDay);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Size = new System.Drawing.Size(1030, 55);
            this.panelTop.Name = "panelTop";
            this.panelTop.TabIndex = 2;
            // 
            // lblFilterDate
            // 
            this.lblFilterDate.AutoSize = true;
            this.lblFilterDate.Location = new System.Drawing.Point(0, 16);
            this.lblFilterDate.Text = "Записи на дату:";
            this.lblFilterDate.Name = "lblFilterDate";
            this.lblFilterDate.TabIndex = 0;
            // 
            // dtpFilterDate
            // 
            this.dtpFilterDate.Location = new System.Drawing.Point(120, 12);
            this.dtpFilterDate.Size = new System.Drawing.Size(160, 25);
            this.dtpFilterDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFilterDate.Name = "dtpFilterDate";
            this.dtpFilterDate.TabIndex = 1;
            this.dtpFilterDate.ValueChanged += new System.EventHandler(this.dtpFilterDate_ValueChanged);
            // 
            // btnToday
            // 
            this.btnToday.Location = new System.Drawing.Point(295, 8);
            this.btnToday.Size = new System.Drawing.Size(110, 34);
            this.btnToday.Text = "Сьогодні";
            this.btnToday.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToday.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToday.UseVisualStyleBackColor = false;
            this.btnToday.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnToday.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnToday.Name = "btnToday";
            this.btnToday.TabIndex = 2;
            this.btnToday.Click += new System.EventHandler(this.btnToday_Click);
            // 
            // btnPrevDay
            // 
            this.btnPrevDay.Location = new System.Drawing.Point(415, 8);
            this.btnPrevDay.Size = new System.Drawing.Size(160, 34);
            this.btnPrevDay.Text = "◄ Попередній день";
            this.btnPrevDay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrevDay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrevDay.UseVisualStyleBackColor = false;
            this.btnPrevDay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnPrevDay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnPrevDay.Name = "btnPrevDay";
            this.btnPrevDay.TabIndex = 3;
            this.btnPrevDay.Click += new System.EventHandler(this.btnPrevDay_Click);
            // 
            // btnNextDay
            // 
            this.btnNextDay.Location = new System.Drawing.Point(585, 8);
            this.btnNextDay.Size = new System.Drawing.Size(160, 34);
            this.btnNextDay.Text = "Наступний день ►";
            this.btnNextDay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNextDay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNextDay.UseVisualStyleBackColor = false;
            this.btnNextDay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnNextDay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnNextDay.Name = "btnNextDay";
            this.btnNextDay.TabIndex = 4;
            this.btnNextDay.Click += new System.EventHandler(this.btnNextDay_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // AppointmentsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1050, 690);
            this.Controls.Add(this.dgvAppointments);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Name = "AppointmentsForm";
            this.Text = "Запис на прийом";
            this.Load += new System.EventHandler(this.AppointmentsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDuration)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.groupAppointment.ResumeLayout(false);
            this.groupAppointment.PerformLayout();
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvAppointments;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.GroupBox groupAppointment;
        private System.Windows.Forms.Label lblPatient;
        private System.Windows.Forms.ComboBox cbPatient;
        private System.Windows.Forms.Label lblDoctor;
        private System.Windows.Forms.ComboBox cbDoctor;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.DateTimePicker dtpTime;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.NumericUpDown numDuration;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.Label lblReason;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancelAppointment;
        private System.Windows.Forms.Label lblOverlapInfo;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblFilterDate;
        private System.Windows.Forms.DateTimePicker dtpFilterDate;
        private System.Windows.Forms.Button btnToday;
        private System.Windows.Forms.Button btnPrevDay;
        private System.Windows.Forms.Button btnNextDay;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}
