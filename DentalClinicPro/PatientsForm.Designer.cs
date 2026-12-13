namespace DentalClinicPro
{
    partial class PatientsForm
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
            this.dgvPatients = new System.Windows.Forms.DataGridView();
            this.panelRight = new System.Windows.Forms.Panel();
            this.groupPatient = new System.Windows.Forms.GroupBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblMiddleName = new System.Windows.Forms.Label();
            this.txtMiddleName = new System.Windows.Forms.TextBox();
            this.lblBirthDate = new System.Windows.Forms.Label();
            this.dtpBirthDate = new System.Windows.Forms.DateTimePicker();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblAllergies = new System.Windows.Forms.Label();
            this.txtAllergies = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.rtbNotes = new System.Windows.Forms.RichTextBox();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnCard = new System.Windows.Forms.Button();
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnResetSearch = new System.Windows.Forms.Button();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatients)).BeginInit();
            this.panelRight.SuspendLayout();
            this.groupPatient.SuspendLayout();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvPatients
            // 
            this.dgvPatients.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPatients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPatients.Name = "dgvPatients";
            this.dgvPatients.TabIndex = 0;
            this.dgvPatients.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPatients_CellClick);
            this.dgvPatients.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPatients_CellDoubleClick);
            // 
            // panelRight
            // 
            this.panelRight.Controls.Add(this.groupPatient);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelRight.AutoScroll = true;
            this.panelRight.Size = new System.Drawing.Size(420, 600);
            this.panelRight.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.panelRight.Name = "panelRight";
            this.panelRight.TabIndex = 1;
            // 
            // groupPatient
            // 
            this.groupPatient.Controls.Add(this.lblLastName);
            this.groupPatient.Controls.Add(this.txtLastName);
            this.groupPatient.Controls.Add(this.lblFirstName);
            this.groupPatient.Controls.Add(this.txtFirstName);
            this.groupPatient.Controls.Add(this.lblMiddleName);
            this.groupPatient.Controls.Add(this.txtMiddleName);
            this.groupPatient.Controls.Add(this.lblBirthDate);
            this.groupPatient.Controls.Add(this.dtpBirthDate);
            this.groupPatient.Controls.Add(this.lblPhone);
            this.groupPatient.Controls.Add(this.txtPhone);
            this.groupPatient.Controls.Add(this.lblEmail);
            this.groupPatient.Controls.Add(this.txtEmail);
            this.groupPatient.Controls.Add(this.lblAddress);
            this.groupPatient.Controls.Add(this.txtAddress);
            this.groupPatient.Controls.Add(this.lblAllergies);
            this.groupPatient.Controls.Add(this.txtAllergies);
            this.groupPatient.Controls.Add(this.lblNotes);
            this.groupPatient.Controls.Add(this.rtbNotes);
            this.groupPatient.Controls.Add(this.btnNew);
            this.groupPatient.Controls.Add(this.btnSave);
            this.groupPatient.Controls.Add(this.btnDelete);
            this.groupPatient.Controls.Add(this.btnCard);
            this.groupPatient.Text = "Дані пацієнта";
            this.groupPatient.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.groupPatient.Padding = new System.Windows.Forms.Padding(10);
            this.groupPatient.Location = new System.Drawing.Point(8, 0);
            this.groupPatient.Size = new System.Drawing.Size(390, 640);
            this.groupPatient.Name = "groupPatient";
            this.groupPatient.TabIndex = 0;
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Location = new System.Drawing.Point(15, 28);
            this.lblLastName.Text = "Прізвище *";
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.TabIndex = 0;
            // 
            // txtLastName
            // 
            this.txtLastName.Location = new System.Drawing.Point(15, 50);
            this.txtLastName.Size = new System.Drawing.Size(355, 25);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.TabIndex = 1;
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Location = new System.Drawing.Point(15, 83);
            this.lblFirstName.Text = "Ім'я *";
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.TabIndex = 2;
            // 
            // txtFirstName
            // 
            this.txtFirstName.Location = new System.Drawing.Point(15, 105);
            this.txtFirstName.Size = new System.Drawing.Size(355, 25);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.TabIndex = 3;
            // 
            // lblMiddleName
            // 
            this.lblMiddleName.AutoSize = true;
            this.lblMiddleName.Location = new System.Drawing.Point(15, 138);
            this.lblMiddleName.Text = "По батькові";
            this.lblMiddleName.Name = "lblMiddleName";
            this.lblMiddleName.TabIndex = 4;
            // 
            // txtMiddleName
            // 
            this.txtMiddleName.Location = new System.Drawing.Point(15, 160);
            this.txtMiddleName.Size = new System.Drawing.Size(355, 25);
            this.txtMiddleName.Name = "txtMiddleName";
            this.txtMiddleName.TabIndex = 5;
            // 
            // lblBirthDate
            // 
            this.lblBirthDate.AutoSize = true;
            this.lblBirthDate.Location = new System.Drawing.Point(15, 193);
            this.lblBirthDate.Text = "Дата народження *";
            this.lblBirthDate.Name = "lblBirthDate";
            this.lblBirthDate.TabIndex = 6;
            // 
            // dtpBirthDate
            // 
            this.dtpBirthDate.Location = new System.Drawing.Point(15, 215);
            this.dtpBirthDate.Size = new System.Drawing.Size(160, 25);
            this.dtpBirthDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBirthDate.Name = "dtpBirthDate";
            this.dtpBirthDate.TabIndex = 7;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(195, 193);
            this.lblPhone.Text = "Телефон *";
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.TabIndex = 8;
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(195, 215);
            this.txtPhone.Size = new System.Drawing.Size(175, 25);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.TabIndex = 9;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(15, 248);
            this.lblEmail.Text = "Електронна пошта";
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.TabIndex = 10;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(15, 270);
            this.txtEmail.Size = new System.Drawing.Size(355, 25);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.TabIndex = 11;
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Location = new System.Drawing.Point(15, 303);
            this.lblAddress.Text = "Адреса";
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.TabIndex = 12;
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(15, 325);
            this.txtAddress.Size = new System.Drawing.Size(355, 25);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.TabIndex = 13;
            // 
            // lblAllergies
            // 
            this.lblAllergies.AutoSize = true;
            this.lblAllergies.Location = new System.Drawing.Point(15, 358);
            this.lblAllergies.Text = "Алергії";
            this.lblAllergies.Name = "lblAllergies";
            this.lblAllergies.TabIndex = 14;
            // 
            // txtAllergies
            // 
            this.txtAllergies.Location = new System.Drawing.Point(15, 380);
            this.txtAllergies.Size = new System.Drawing.Size(355, 25);
            this.txtAllergies.Name = "txtAllergies";
            this.txtAllergies.TabIndex = 15;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new System.Drawing.Point(15, 413);
            this.lblNotes.Text = "Медичні примітки";
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.TabIndex = 16;
            // 
            // rtbNotes
            // 
            this.rtbNotes.Location = new System.Drawing.Point(15, 435);
            this.rtbNotes.Size = new System.Drawing.Size(355, 80);
            this.rtbNotes.Text = "";
            this.rtbNotes.Name = "rtbNotes";
            this.rtbNotes.TabIndex = 17;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(15, 528);
            this.btnNew.Size = new System.Drawing.Size(170, 34);
            this.btnNew.Text = "Новий";
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnNew.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnNew.Name = "btnNew";
            this.btnNew.TabIndex = 18;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(200, 528);
            this.btnSave.Size = new System.Drawing.Size(170, 34);
            this.btnSave.Text = "Зберегти";
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Name = "btnSave";
            this.btnSave.TabIndex = 19;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(15, 572);
            this.btnDelete.Size = new System.Drawing.Size(170, 34);
            this.btnDelete.Text = "Видалити";
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.TabIndex = 20;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnCard
            // 
            this.btnCard.Location = new System.Drawing.Point(200, 572);
            this.btnCard.Size = new System.Drawing.Size(170, 34);
            this.btnCard.Text = "Картка пацієнта";
            this.btnCard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCard.UseVisualStyleBackColor = false;
            this.btnCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnCard.Name = "btnCard";
            this.btnCard.TabIndex = 21;
            this.btnCard.Click += new System.EventHandler(this.btnCard_Click);
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.lblSearch);
            this.panelTop.Controls.Add(this.txtSearch);
            this.panelTop.Controls.Add(this.btnSearch);
            this.panelTop.Controls.Add(this.btnResetSearch);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Size = new System.Drawing.Size(1030, 55);
            this.panelTop.Name = "panelTop";
            this.panelTop.TabIndex = 2;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(0, 16);
            this.lblSearch.Text = "Пошук (ПІБ або телефон):";
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.TabIndex = 0;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(185, 12);
            this.txtSearch.Size = new System.Drawing.Size(300, 25);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TabIndex = 1;
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(500, 8);
            this.btnSearch.Size = new System.Drawing.Size(110, 34);
            this.btnSearch.Text = "Знайти";
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnResetSearch
            // 
            this.btnResetSearch.Location = new System.Drawing.Point(620, 8);
            this.btnResetSearch.Size = new System.Drawing.Size(110, 34);
            this.btnResetSearch.Text = "Скинути";
            this.btnResetSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetSearch.UseVisualStyleBackColor = false;
            this.btnResetSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnResetSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnResetSearch.Name = "btnResetSearch";
            this.btnResetSearch.TabIndex = 3;
            this.btnResetSearch.Click += new System.EventHandler(this.btnResetSearch_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // PatientsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1050, 690);
            this.Controls.Add(this.dgvPatients);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Name = "PatientsForm";
            this.Text = "Пацієнти";
            this.Load += new System.EventHandler(this.PatientsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatients)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.groupPatient.ResumeLayout(false);
            this.groupPatient.PerformLayout();
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvPatients;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.GroupBox groupPatient;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblMiddleName;
        private System.Windows.Forms.TextBox txtMiddleName;
        private System.Windows.Forms.Label lblBirthDate;
        private System.Windows.Forms.DateTimePicker dtpBirthDate;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblAllergies;
        private System.Windows.Forms.TextBox txtAllergies;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.RichTextBox rtbNotes;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnCard;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnResetSearch;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}
