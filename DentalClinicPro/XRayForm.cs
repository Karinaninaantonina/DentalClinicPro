using System;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DentalClinicPro
{
    /// <summary>
    /// Рентгенівські знімки. Зображення зберігаються безпосередньо в базі даних (LONGBLOB).
    /// </summary>
    public partial class XRayForm : Form
    {
        private const long MaxFileSize = 20L * 1024 * 1024;   // обмеження розміру файлу — 20 МБ

        private byte[] newImageBytes;      // байти нового (ще не збереженого) знімка
        private string newFileName;
        private Image currentImage;        // зображення, яке зараз показано
        private int selectedXrayId = 0;    // знімок, вибраний у таблиці
        private int fitZoom = 100;         // початковий масштаб (вписування у вікно)
        private bool loading = false;

        public XRayForm()
        {
            InitializeComponent();
        }

        private void XRayForm_Load(object sender, EventArgs e)
        {
            UiHelper.StyleGrid(dgvXrays);
            loading = true;
            try
            {
                UiHelper.LoadPatients(cbPatient, false);
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
            finally
            {
                loading = false;
            }
        }

        private void cbPatient_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading)
                return;

            int patientId = UiHelper.GetId(cbPatient);
            ClearViewer();
            ClearNewImage();
            try
            {
                UiHelper.FillCombo(cbVisit,
                    "SELECT id, CONCAT(DATE_FORMAT(appointment_date, '%d.%m.%Y'), ' ', TIME_FORMAT(start_time, '%H:%i'), " +
                    "' — ', IFNULL(reason, '')) AS visit_name " +
                    "FROM appointments WHERE patient_id = @pid AND status <> 'Скасовано' " +
                    "ORDER BY appointment_date DESC, start_time DESC",
                    "visit_name", "id", Database.P("@pid", patientId));
                if (cbVisit.Items.Count > 0)
                    cbVisit.SelectedIndex = 0;
                LoadXrays();
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        // Список знімків пацієнта (без самих байтів зображення — вони завантажуються лише при виборі)
        private void LoadXrays()
        {
            dgvXrays.DataSource = Database.GetTable(
                "SELECT x.id, DATE_FORMAT(x.uploaded_at, '%d.%m.%Y %H:%i') AS `Завантажено`, " +
                "DATE_FORMAT(a.appointment_date, '%d.%m.%Y') AS `Візит`, x.description AS `Опис`, " +
                "ROUND(LENGTH(x.image_data) / 1024) AS `Розмір, КБ` " +
                "FROM xrays x JOIN appointments a ON a.id = x.appointment_id " +
                "WHERE x.patient_id = @pid ORDER BY x.uploaded_at DESC",
                Database.P("@pid", UiHelper.GetId(cbPatient)));
            UiHelper.HideColumns(dgvXrays, "id");
        }

        // ---------------- Завантаження нового знімка ----------------

        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            if (UiHelper.GetId(cbPatient) == 0)
            {
                UiHelper.ShowWarning("Спочатку виберіть пацієнта.");
                return;
            }
            if (openFileDialog.ShowDialog() != DialogResult.OK)
                return;

            byte[] bytes;
            string error;
            if (!ReadImageFile(openFileDialog.FileName, out bytes, out error))
            {
                UiHelper.ShowWarning(error);
                return;
            }

            newImageBytes = bytes;
            newFileName = Path.GetFileName(openFileDialog.FileName);
            lblFile.Text = newFileName + " (" + (bytes.Length / 1024) + " КБ) — не збережено";
            lblFile.ForeColor = Color.DarkOrange;
            dgvXrays.ClearSelection();
            ShowImage(bytes);
            lblImageInfo.Text = "Новий знімок — натисніть «Зберегти», щоб записати його в базу даних";
        }

        // Перевірка файлу: розширення, розмір, можливість декодування, реальний формат
        private bool ReadImageFile(string path, out byte[] bytes, out string error)
        {
            bytes = null;
            error = "";

            string extension = Path.GetExtension(path).ToLower();
            if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
            {
                error = "Підтримуються лише файли JPG, JPEG та PNG.";
                return false;
            }

            FileInfo info = new FileInfo(path);
            if (info.Length == 0)
            {
                error = "Файл порожній.";
                return false;
            }
            if (info.Length > MaxFileSize)
            {
                error = "Розмір файлу перевищує 20 МБ.";
                return false;
            }

            try
            {
                bytes = File.ReadAllBytes(path);
                using (MemoryStream stream = new MemoryStream(bytes))
                using (Image image = Image.FromStream(stream, false, true))
                {
                    if (!image.RawFormat.Equals(ImageFormat.Jpeg) && !image.RawFormat.Equals(ImageFormat.Png))
                    {
                        error = "Вміст файлу не є зображенням JPG або PNG.";
                        return false;
                    }
                }
                return true;
            }
            catch (ArgumentException)
            {
                error = "Не вдалося прочитати зображення. Можливо, файл пошкоджений.";
                return false;
            }
            catch (IOException ex)
            {
                error = "Не вдалося відкрити файл: " + ex.Message;
                return false;
            }
        }

        // Збереження знімка в базі даних (параметр типу LONGBLOB)
        private void btnSave_Click(object sender, EventArgs e)
        {
            int patientId = UiHelper.GetId(cbPatient);
            int visitId = UiHelper.GetId(cbVisit);
            if (patientId == 0 || visitId == 0)
            {
                UiHelper.ShowWarning("Виберіть пацієнта та візит.\nЯкщо візитів немає, спочатку створіть запис на прийом.");
                return;
            }
            if (newImageBytes == null)
            {
                UiHelper.ShowWarning("Спочатку завантажте знімок кнопкою «Завантажити знімок».");
                return;
            }

            try
            {
                MySqlParameter imageParameter = new MySqlParameter("@image", MySqlDbType.LongBlob);
                imageParameter.Value = newImageBytes;

                Database.Execute(
                    "INSERT INTO xrays (patient_id, appointment_id, file_name, description, image_data) " +
                    "VALUES (@pid, @visit, @file, @description, @image)",
                    Database.P("@pid", patientId),
                    Database.P("@visit", visitId),
                    Database.P("@file", newFileName),
                    Database.P("@description", UiHelper.NullIfEmpty(txtDescription.Text)),
                    imageParameter);

                ClearNewImage();
                LoadXrays();
                lblImageInfo.Text = "Знімок збережено в базі даних";
                UiHelper.ShowInfo("Знімок збережено.");
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        private void ClearNewImage()
        {
            newImageBytes = null;
            newFileName = null;
            txtDescription.Clear();
            lblFile.Text = "Файл не вибрано";
            lblFile.ForeColor = Color.Gray;
        }

        // ---------------- Перегляд та видалення ----------------

        // Вибір знімка в таблиці — читаємо байти з бази та показуємо
        private void dgvXrays_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                int id = UiHelper.GetSelectedId(dgvXrays);
                DataTable table = Database.GetTable(
                    "SELECT file_name, description, uploaded_at, image_data FROM xrays WHERE id = @id",
                    Database.P("@id", id));
                if (table.Rows.Count == 0)
                    return;

                DataRow row = table.Rows[0];
                ClearNewImage();
                ShowImage((byte[])row["image_data"]);
                selectedXrayId = id;
                lblImageInfo.Text = "Завантажено: " + Convert.ToDateTime(row["uploaded_at"]).ToString("dd.MM.yyyy HH:mm") +
                                    "   |   Файл: " + row["file_name"] +
                                    "   |   Опис: " + (UiHelper.Str(row["description"]) == "" ? "—" : row["description"].ToString());
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = selectedXrayId;
            if (id == 0)
            {
                UiHelper.ShowWarning("Виберіть знімок у таблиці.");
                return;
            }
            if (!UiHelper.Confirm("Видалити вибраний знімок з бази даних?"))
                return;

            try
            {
                Database.Execute("DELETE FROM xrays WHERE id = @id", Database.P("@id", id));
                ClearViewer();
                LoadXrays();
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        // ---------------- Відображення та масштабування ----------------

        private void ShowImage(byte[] bytes)
        {
            ClearViewer();
            using (MemoryStream stream = new MemoryStream(bytes))
            using (Image temp = Image.FromStream(stream))
            {
                // Робимо копію, щоб зображення не залежало від потоку
                currentImage = new Bitmap(temp);
            }
            pictureXray.Image = currentImage;

            // Початковий масштаб — вписати знімок у вікно (не більше 100 %)
            double scaleX = (double)(panelImage.ClientSize.Width - 20) / currentImage.Width;
            double scaleY = (double)(panelImage.ClientSize.Height - 20) / currentImage.Height;
            fitZoom = (int)(Math.Min(1.0, Math.Min(scaleX, scaleY)) * 100);
            fitZoom = Math.Max(trackZoom.Minimum, fitZoom);

            SetZoom(fitZoom);
        }

        private void ClearViewer()
        {
            pictureXray.Image = null;
            if (currentImage != null)
            {
                currentImage.Dispose();
                currentImage = null;
            }
            pictureXray.Size = new Size(100, 100);
            selectedXrayId = 0;
            lblImageInfo.Text = "Знімок не вибрано";
        }

        private void SetZoom(int percent)
        {
            if (trackZoom.Value == percent)
                ApplyZoom();            // подія ValueChanged не спрацює, тому застосовуємо вручну
            else
                trackZoom.Value = percent;
        }

        // Зміна розміру PictureBox відповідно до масштабу; Panel з AutoScroll дає прокрутку
        private void ApplyZoom()
        {
            lblZoomValue.Text = trackZoom.Value + "%";
            if (currentImage == null)
                return;

            pictureXray.Width = currentImage.Width * trackZoom.Value / 100;
            pictureXray.Height = currentImage.Height * trackZoom.Value / 100;
        }

        private void trackZoom_ValueChanged(object sender, EventArgs e)
        {
            ApplyZoom();
        }

        private void btnResetZoom_Click(object sender, EventArgs e)
        {
            SetZoom(fitZoom);
            panelImage.AutoScrollPosition = new Point(0, 0);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            ClearViewer();
            base.OnFormClosed(e);
        }
    }
}
