namespace DentalClinicPro
{
    partial class XRayForm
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
            this.panelViewer = new System.Windows.Forms.Panel();
            this.panelImage = new System.Windows.Forms.Panel();
            this.pictureXray = new System.Windows.Forms.PictureBox();
            this.lblImageInfo = new System.Windows.Forms.Label();
            this.panelZoom = new System.Windows.Forms.Panel();
            this.lblZoom = new System.Windows.Forms.Label();
            this.trackZoom = new System.Windows.Forms.TrackBar();
            this.lblZoomValue = new System.Windows.Forms.Label();
            this.btnResetZoom = new System.Windows.Forms.Button();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.groupList = new System.Windows.Forms.GroupBox();
            this.dgvXrays = new System.Windows.Forms.DataGridView();
            this.groupNew = new System.Windows.Forms.GroupBox();
            this.lblFile = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.btnLoadImage = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblLimit = new System.Windows.Forms.Label();
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblPatient = new System.Windows.Forms.Label();
            this.cbPatient = new System.Windows.Forms.ComboBox();
            this.lblVisit = new System.Windows.Forms.Label();
            this.cbVisit = new System.Windows.Forms.ComboBox();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.panelViewer.SuspendLayout();
            this.panelImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureXray)).BeginInit();
            this.panelZoom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackZoom)).BeginInit();
            this.panelLeft.SuspendLayout();
            this.groupList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvXrays)).BeginInit();
            this.groupNew.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelViewer
            // 
            this.panelViewer.Controls.Add(this.panelImage);
            this.panelViewer.Controls.Add(this.lblImageInfo);
            this.panelViewer.Controls.Add(this.panelZoom);
            this.panelViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelViewer.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.panelViewer.Name = "panelViewer";
            this.panelViewer.TabIndex = 0;
            // 
            // panelImage
            // 
            this.panelImage.Controls.Add(this.pictureXray);
            this.panelImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelImage.AutoScroll = true;
            this.panelImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(60)))), ((int)(((byte)(70)))));
            this.panelImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelImage.Name = "panelImage";
            this.panelImage.TabIndex = 0;
            // 
            // pictureXray
            // 
            this.pictureXray.Location = new System.Drawing.Point(0, 0);
            this.pictureXray.Size = new System.Drawing.Size(100, 100);
            this.pictureXray.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureXray.TabStop = false;
            this.pictureXray.Name = "pictureXray";
            this.pictureXray.TabIndex = 0;
            // 
            // lblImageInfo
            // 
            this.lblImageInfo.AutoSize = false;
            this.lblImageInfo.Location = new System.Drawing.Point(0, 0);
            this.lblImageInfo.Size = new System.Drawing.Size(600, 32);
            this.lblImageInfo.Text = "Знімок не вибрано";
            this.lblImageInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblImageInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblImageInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.lblImageInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblImageInfo.Name = "lblImageInfo";
            this.lblImageInfo.TabIndex = 1;
            // 
            // panelZoom
            // 
            this.panelZoom.Controls.Add(this.lblZoom);
            this.panelZoom.Controls.Add(this.trackZoom);
            this.panelZoom.Controls.Add(this.lblZoomValue);
            this.panelZoom.Controls.Add(this.btnResetZoom);
            this.panelZoom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelZoom.Size = new System.Drawing.Size(600, 55);
            this.panelZoom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(247)))));
            this.panelZoom.Name = "panelZoom";
            this.panelZoom.TabIndex = 2;
            // 
            // lblZoom
            // 
            this.lblZoom.AutoSize = true;
            this.lblZoom.Location = new System.Drawing.Point(10, 17);
            this.lblZoom.Text = "Масштаб:";
            this.lblZoom.Name = "lblZoom";
            this.lblZoom.TabIndex = 0;
            // 
            // trackZoom
            // 
            this.trackZoom.Location = new System.Drawing.Point(85, 8);
            this.trackZoom.Size = new System.Drawing.Size(260, 45);
            this.trackZoom.Minimum = 10;
            this.trackZoom.Maximum = 300;
            this.trackZoom.Value = 100;
            this.trackZoom.TickFrequency = 10;
            this.trackZoom.SmallChange = 10;
            this.trackZoom.LargeChange = 25;
            this.trackZoom.AutoSize = false;
            this.trackZoom.Name = "trackZoom";
            this.trackZoom.TabIndex = 1;
            this.trackZoom.ValueChanged += new System.EventHandler(this.trackZoom_ValueChanged);
            // 
            // lblZoomValue
            // 
            this.lblZoomValue.AutoSize = false;
            this.lblZoomValue.Location = new System.Drawing.Point(350, 17);
            this.lblZoomValue.Size = new System.Drawing.Size(60, 23);
            this.lblZoomValue.Text = "100%";
            this.lblZoomValue.Name = "lblZoomValue";
            this.lblZoomValue.TabIndex = 2;
            // 
            // btnResetZoom
            // 
            this.btnResetZoom.Location = new System.Drawing.Point(415, 10);
            this.btnResetZoom.Size = new System.Drawing.Size(180, 34);
            this.btnResetZoom.Text = "Початковий масштаб";
            this.btnResetZoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetZoom.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetZoom.UseVisualStyleBackColor = false;
            this.btnResetZoom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnResetZoom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnResetZoom.Name = "btnResetZoom";
            this.btnResetZoom.TabIndex = 3;
            this.btnResetZoom.Click += new System.EventHandler(this.btnResetZoom_Click);
            // 
            // panelLeft
            // 
            this.panelLeft.Controls.Add(this.groupList);
            this.panelLeft.Controls.Add(this.groupNew);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Size = new System.Drawing.Size(420, 600);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.TabIndex = 1;
            // 
            // groupList
            // 
            this.groupList.Controls.Add(this.dgvXrays);
            this.groupList.Text = "Знімки пацієнта";
            this.groupList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.groupList.Padding = new System.Windows.Forms.Padding(10);
            this.groupList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupList.Name = "groupList";
            this.groupList.TabIndex = 0;
            // 
            // dgvXrays
            // 
            this.dgvXrays.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvXrays.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvXrays.Name = "dgvXrays";
            this.dgvXrays.TabIndex = 0;
            this.dgvXrays.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvXrays_CellClick);
            // 
            // groupNew
            // 
            this.groupNew.Controls.Add(this.lblFile);
            this.groupNew.Controls.Add(this.lblDescription);
            this.groupNew.Controls.Add(this.txtDescription);
            this.groupNew.Controls.Add(this.btnLoadImage);
            this.groupNew.Controls.Add(this.btnSave);
            this.groupNew.Controls.Add(this.btnDelete);
            this.groupNew.Controls.Add(this.lblLimit);
            this.groupNew.Text = "Новий знімок / дії";
            this.groupNew.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.groupNew.Padding = new System.Windows.Forms.Padding(10);
            this.groupNew.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupNew.Size = new System.Drawing.Size(420, 240);
            this.groupNew.Name = "groupNew";
            this.groupNew.TabIndex = 1;
            // 
            // lblFile
            // 
            this.lblFile.AutoSize = false;
            this.lblFile.Location = new System.Drawing.Point(15, 28);
            this.lblFile.Size = new System.Drawing.Size(390, 23);
            this.lblFile.Text = "Файл не вибрано";
            this.lblFile.ForeColor = System.Drawing.Color.Gray;
            this.lblFile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFile.Name = "lblFile";
            this.lblFile.TabIndex = 0;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(15, 55);
            this.lblDescription.Text = "Опис знімка";
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.TabIndex = 1;
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(15, 77);
            this.txtDescription.Size = new System.Drawing.Size(390, 55);
            this.txtDescription.Multiline = true;
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.TabIndex = 2;
            // 
            // btnLoadImage
            // 
            this.btnLoadImage.Location = new System.Drawing.Point(15, 142);
            this.btnLoadImage.Size = new System.Drawing.Size(190, 34);
            this.btnLoadImage.Text = "Завантажити знімок";
            this.btnLoadImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoadImage.UseVisualStyleBackColor = false;
            this.btnLoadImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnLoadImage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnLoadImage.Name = "btnLoadImage";
            this.btnLoadImage.TabIndex = 3;
            this.btnLoadImage.Click += new System.EventHandler(this.btnLoadImage_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(215, 142);
            this.btnSave.Size = new System.Drawing.Size(190, 34);
            this.btnSave.Text = "Зберегти";
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Name = "btnSave";
            this.btnSave.TabIndex = 4;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(15, 186);
            this.btnDelete.Size = new System.Drawing.Size(190, 34);
            this.btnDelete.Text = "Видалити";
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(252)))));
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(60)))), ((int)(((byte)(110)))));
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // lblLimit
            // 
            this.lblLimit.AutoSize = true;
            this.lblLimit.Location = new System.Drawing.Point(215, 194);
            this.lblLimit.Text = "JPG, JPEG, PNG до 20 МБ";
            this.lblLimit.ForeColor = System.Drawing.Color.Gray;
            this.lblLimit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblLimit.Name = "lblLimit";
            this.lblLimit.TabIndex = 6;
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.lblPatient);
            this.panelTop.Controls.Add(this.cbPatient);
            this.panelTop.Controls.Add(this.lblVisit);
            this.panelTop.Controls.Add(this.cbVisit);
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
            this.cbPatient.Location = new System.Drawing.Point(70, 12);
            this.cbPatient.Size = new System.Drawing.Size(320, 25);
            this.cbPatient.FormattingEnabled = true;
            this.cbPatient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPatient.Name = "cbPatient";
            this.cbPatient.TabIndex = 1;
            this.cbPatient.SelectedIndexChanged += new System.EventHandler(this.cbPatient_SelectedIndexChanged);
            // 
            // lblVisit
            // 
            this.lblVisit.AutoSize = true;
            this.lblVisit.Location = new System.Drawing.Point(410, 16);
            this.lblVisit.Text = "Візит:";
            this.lblVisit.Name = "lblVisit";
            this.lblVisit.TabIndex = 2;
            // 
            // cbVisit
            // 
            this.cbVisit.Location = new System.Drawing.Point(465, 12);
            this.cbVisit.Size = new System.Drawing.Size(380, 25);
            this.cbVisit.FormattingEnabled = true;
            this.cbVisit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbVisit.Name = "cbVisit";
            this.cbVisit.TabIndex = 3;
            // 
            // openFileDialog
            // 
            this.openFileDialog.Filter = "Зображення (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
            this.openFileDialog.Title = "Виберіть рентгенівський знімок";
            // 
            // XRayForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1050, 690);
            this.Controls.Add(this.panelViewer);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Name = "XRayForm";
            this.Text = "Рентгенівські знімки";
            this.Load += new System.EventHandler(this.XRayForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureXray)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackZoom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvXrays)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.groupNew.ResumeLayout(false);
            this.groupNew.PerformLayout();
            this.groupList.ResumeLayout(false);
            this.groupList.PerformLayout();
            this.panelLeft.ResumeLayout(false);
            this.panelLeft.PerformLayout();
            this.panelZoom.ResumeLayout(false);
            this.panelZoom.PerformLayout();
            this.panelImage.ResumeLayout(false);
            this.panelImage.PerformLayout();
            this.panelViewer.ResumeLayout(false);
            this.panelViewer.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelViewer;
        private System.Windows.Forms.Panel panelImage;
        private System.Windows.Forms.PictureBox pictureXray;
        private System.Windows.Forms.Label lblImageInfo;
        private System.Windows.Forms.Panel panelZoom;
        private System.Windows.Forms.Label lblZoom;
        private System.Windows.Forms.TrackBar trackZoom;
        private System.Windows.Forms.Label lblZoomValue;
        private System.Windows.Forms.Button btnResetZoom;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.GroupBox groupList;
        private System.Windows.Forms.DataGridView dgvXrays;
        private System.Windows.Forms.GroupBox groupNew;
        private System.Windows.Forms.Label lblFile;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Button btnLoadImage;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblLimit;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblPatient;
        private System.Windows.Forms.ComboBox cbPatient;
        private System.Windows.Forms.Label lblVisit;
        private System.Windows.Forms.ComboBox cbVisit;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
    }
}
