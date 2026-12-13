using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DentalClinicPro
{
    /// <summary>
    /// Запис пацієнтів на прийом з перевіркою перетину часу в одного лікаря.
    /// </summary>
    public partial class AppointmentsForm : Form
    {
        private const string StatusPlanned = "Заплановано";
        private const string StatusCancelled = "Скасовано";

        private int selectedAppointmentId = 0;

        public AppointmentsForm()
        {
            InitializeComponent();
        }

        private void AppointmentsForm_Load(object sender, EventArgs e)
        {
            UiHelper.StyleGrid(dgvAppointments);
            try
            {
                UiHelper.LoadPatients(cbPatient, false);
                UiHelper.LoadDoctors(cbDoctor);
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
            dtpFilterDate.Value = DateTime.Today;
            ClearFields();
            LoadAppointments();
        }

        // Записи на вибрану дату
        private void LoadAppointments()
        {
            try
            {
                dgvAppointments.DataSource = Database.GetTable(
                    "SELECT a.id, TIME_FORMAT(a.start_time, '%H:%i') AS `Початок`, " +
                    "TIME_FORMAT(ADDTIME(a.start_time, SEC_TO_TIME(a.duration_min * 60)), '%H:%i') AS `Кінець`, " +
                    "CONCAT(p.last_name, ' ', p.first_name) AS `Пацієнт`, p.phone AS `Телефон`, " +
                    "u.full_name AS `Лікар`, a.reason AS `Причина`, a.status AS `Статус` " +
                    "FROM appointments a " +
                    "JOIN patients p ON p.id = a.patient_id " +
                    "JOIN users u ON u.id = a.doctor_id " +
                    "WHERE a.appointment_date = @date " +
                    "ORDER BY a.start_time",
                    Database.P("@date", dtpFilterDate.Value.Date));
                UiHelper.HideColumns(dgvAppointments, "id");
                UiHelper.SelectRow(dgvAppointments, selectedAppointmentId);
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        // Скасовані записи показуємо сірим, завершені — зеленуватим
        private void dgvAppointments_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvAppointments.Rows)
            {
                string status = UiHelper.Str(row.Cells["Статус"].Value);
                if (status == StatusCancelled)
                    row.DefaultCellStyle.ForeColor = Color.Gray;
                else if (status == "Завершено")
                    row.DefaultCellStyle.BackColor = Color.FromArgb(232, 245, 233);
            }
        }

        private void dtpFilterDate_ValueChanged(object sender, EventArgs e)
        {
            LoadAppointments();
        }

        private void btnToday_Click(object sender, EventArgs e)
        {
            dtpFilterDate.Value = DateTime.Today;
        }

        private void btnPrevDay_Click(object sender, EventArgs e)
        {
            dtpFilterDate.Value = dtpFilterDate.Value.AddDays(-1);
        }

        private void btnNextDay_Click(object sender, EventArgs e)
        {
            dtpFilterDate.Value = dtpFilterDate.Value.AddDays(1);
        }

        private void dgvAppointments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            ShowAppointment(UiHelper.GetSelectedId(dgvAppointments));
        }

        private void ShowAppointment(int id)
        {
            try
            {
                DataTable table = Database.GetTable("SELECT * FROM appointments WHERE id = @id", Database.P("@id", id));
                if (table.Rows.Count == 0)
                    return;

                DataRow row = table.Rows[0];
                selectedAppointmentId = id;
                cbPatient.SelectedValue = row["patient_id"];
                cbDoctor.SelectedValue = row["doctor_id"];
                dtpDate.Value = Convert.ToDateTime(row["appointment_date"]);
                dtpTime.Value = DateTime.Today.Add((TimeSpan)row["start_time"]);
                numDuration.Value = Convert.ToDecimal(row["duration_min"]);
                cbStatus.SelectedItem = row["status"].ToString();
                txtReason.Text = UiHelper.Str(row["reason"]);
                groupAppointment.Text = "Запис на прийом (редагування)";
                errorProvider.Clear();
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        private void ClearFields()
        {
            selectedAppointmentId = 0;
            cbPatient.SelectedIndex = -1;
            if (Session.IsDentist)
                cbDoctor.SelectedValue = Session.UserId;
            else
                cbDoctor.SelectedIndex = cbDoctor.Items.Count > 0 ? 0 : -1;
            dtpDate.Value = dtpFilterDate.Value.Date;
            dtpTime.Value = DateTime.Today.AddHours(9);
            numDuration.Value = 30;
            cbStatus.SelectedItem = StatusPlanned;
            txtReason.Clear();
            groupAppointment.Text = "Запис на прийом (новий)";
            errorProvider.Clear();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearFields();
            dgvAppointments.ClearSelection();
        }

        private bool ValidateFields()
        {
            errorProvider.Clear();
            bool ok = true;
            if (UiHelper.GetId(cbPatient) == 0)
            {
                errorProvider.SetError(cbPatient, "Виберіть пацієнта");
                ok = false;
            }
            if (UiHelper.GetId(cbDoctor) == 0)
            {
                errorProvider.SetError(cbDoctor, "Виберіть лікаря");
                ok = false;
            }
            if (cbStatus.SelectedIndex < 0)
            {
                errorProvider.SetError(cbStatus, "Виберіть статус");
                ok = false;
            }

            // Прийом має закінчитися в той самий день
            TimeSpan start = GetStartTime();
            if (start.TotalMinutes + (double)numDuration.Value > 24 * 60)
            {
                errorProvider.SetError(numDuration, "Прийом не може тривати після 24:00");
                ok = false;
            }

            if (!ok)
                UiHelper.ShowWarning("Заповніть обов'язкові поля.");
            return ok;
        }

        // Час початку без секунд
        private TimeSpan GetStartTime()
        {
            return new TimeSpan(dtpTime.Value.Hour, dtpTime.Value.Minute, 0);
        }

        // Перевірка: чи є в лікаря інший активний прийом, що перетинається в часі.
        // Два інтервали [s1; e1) та [s2; e2) перетинаються, якщо s1 < e2 і s2 < e1
        private bool HasOverlap(int doctorId, DateTime date, TimeSpan start, int duration, int excludeId)
        {
            int startSec = (int)start.TotalSeconds;
            int endSec = startSec + duration * 60;

            object count = Database.GetValue(
                "SELECT COUNT(*) FROM appointments " +
                "WHERE doctor_id = @doctor AND appointment_date = @date AND status <> @cancelled AND id <> @id " +
                "AND TIME_TO_SEC(start_time) < @end AND TIME_TO_SEC(start_time) + duration_min * 60 > @start",
                Database.P("@doctor", doctorId),
                Database.P("@date", date.Date),
                Database.P("@cancelled", StatusCancelled),
                Database.P("@id", excludeId),
                Database.P("@start", startSec),
                Database.P("@end", endSec));

            return Convert.ToInt32(count) > 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            int doctorId = UiHelper.GetId(cbDoctor);
            string status = cbStatus.SelectedItem.ToString();
            TimeSpan start = GetStartTime();
            int duration = (int)numDuration.Value;

            try
            {
                if (status != StatusCancelled &&
                    HasOverlap(doctorId, dtpDate.Value, start, duration, selectedAppointmentId))
                {
                    UiHelper.ShowWarning("У вибраного лікаря вже є прийом, який перетинається з цим часом.\n" +
                                         "Виберіть інший час або іншого лікаря.");
                    return;
                }

                MySqlParameter[] parameters =
                {
                    Database.P("@patient", UiHelper.GetId(cbPatient)),
                    Database.P("@doctor", doctorId),
                    Database.P("@date", dtpDate.Value.Date),
                    Database.P("@start", start),
                    Database.P("@duration", duration),
                    Database.P("@reason", UiHelper.NullIfEmpty(txtReason.Text)),
                    Database.P("@status", status),
                    Database.P("@id", selectedAppointmentId)
                };

                if (selectedAppointmentId == 0)
                {
                    selectedAppointmentId = Database.Insert(
                        "INSERT INTO appointments (patient_id, doctor_id, appointment_date, start_time, duration_min, reason, status) " +
                        "VALUES (@patient, @doctor, @date, @start, @duration, @reason, @status)", parameters);
                    UiHelper.ShowInfo("Запис на прийом створено.");
                }
                else
                {
                    Database.Execute(
                        "UPDATE appointments SET patient_id = @patient, doctor_id = @doctor, appointment_date = @date, " +
                        "start_time = @start, duration_min = @duration, reason = @reason, status = @status WHERE id = @id",
                        parameters);
                    UiHelper.ShowInfo("Запис на прийом збережено.");
                }

                groupAppointment.Text = "Запис на прийом (редагування)";
                // Переходимо на дату збереженого запису
                if (dtpFilterDate.Value.Date != dtpDate.Value.Date)
                    dtpFilterDate.Value = dtpDate.Value.Date;   // викличе LoadAppointments
                else
                    LoadAppointments();
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        // Скасування прийому (запис не видаляється, щоб зберегти історію)
        private void btnCancelAppointment_Click(object sender, EventArgs e)
        {
            if (selectedAppointmentId == 0)
            {
                UiHelper.ShowWarning("Виберіть запис у таблиці.");
                return;
            }
            if (!UiHelper.Confirm("Скасувати вибраний прийом?"))
                return;

            try
            {
                Database.Execute("UPDATE appointments SET status = @status WHERE id = @id",
                    Database.P("@status", StatusCancelled), Database.P("@id", selectedAppointmentId));
                cbStatus.SelectedItem = StatusCancelled;
                LoadAppointments();
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }
    }
}
