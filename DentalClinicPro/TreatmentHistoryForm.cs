using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DentalClinicPro
{
    /// <summary>
    /// Історія лікування: кожна процедура прив'язана до пацієнта, лікаря, візиту та номера зуба.
    /// </summary>
    public partial class TreatmentHistoryForm : Form
    {
        private int selectedRecordId = 0;
        private bool loading = false;   // блокує обробники подій під час заповнення полів

        public TreatmentHistoryForm()
        {
            InitializeComponent();
        }

        private void TreatmentHistoryForm_Load(object sender, EventArgs e)
        {
            UiHelper.StyleGrid(dgvHistory);
            dtpFrom.Value = DateTime.Today.AddMonths(-3);
            dtpTo.Value = DateTime.Today;
            cbFilterTooth.SelectedIndex = 0;

            loading = true;
            try
            {
                UiHelper.LoadPatients(cbFilterPatient, true);
                UiHelper.LoadPatients(cbPatient, false);
                UiHelper.LoadDoctors(cbDoctor);
                // Неактивні послуги теж завантажуємо, щоб можна було відкрити старі записи
                UiHelper.FillCombo(cbService,
                    "SELECT id, IF(is_active = 1, name, CONCAT(name, ' (неактивна)')) AS name, price " +
                    "FROM services ORDER BY is_active DESC, name", "name", "id");
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
            finally
            {
                loading = false;
            }

            ClearFields();
            LoadHistory();
        }

        // Завантаження записів з урахуванням фільтрів
        private void LoadHistory()
        {
            int tooth = 0;
            if (cbFilterTooth.SelectedIndex > 0)
                tooth = int.Parse(cbFilterTooth.SelectedItem.ToString());

            try
            {
                dgvHistory.DataSource = Database.GetTable(
                    "SELECT th.id, DATE_FORMAT(th.procedure_date, '%d.%m.%Y') AS `Дата`, " +
                    "CONCAT(p.last_name, ' ', p.first_name) AS `Пацієнт`, th.tooth_number AS `Зуб`, " +
                    "s.name AS `Послуга`, th.description AS `Опис`, u.full_name AS `Лікар`, th.cost AS `Вартість, грн` " +
                    "FROM treatment_history th " +
                    "JOIN patients p ON p.id = th.patient_id " +
                    "JOIN services s ON s.id = th.service_id " +
                    "JOIN users u ON u.id = th.doctor_id " +
                    "WHERE (@pid = 0 OR th.patient_id = @pid) " +
                    "AND (@tooth = 0 OR th.tooth_number = @tooth) " +
                    "AND (@useDates = 0 OR th.procedure_date BETWEEN @from AND @to) " +
                    "ORDER BY th.procedure_date DESC, th.id DESC",
                    Database.P("@pid", UiHelper.GetId(cbFilterPatient)),
                    Database.P("@tooth", tooth),
                    Database.P("@useDates", chkFilterDates.Checked ? 1 : 0),
                    Database.P("@from", dtpFrom.Value.Date),
                    Database.P("@to", dtpTo.Value.Date));
                UiHelper.HideColumns(dgvHistory, "id");
                UiHelper.MoneyColumns(dgvHistory, "Вартість, грн");
                UiHelper.SelectRow(dgvHistory, selectedRecordId);
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            LoadHistory();
        }

        private void btnResetFilter_Click(object sender, EventArgs e)
        {
            cbFilterPatient.SelectedIndex = 0;
            cbFilterTooth.SelectedIndex = 0;
            chkFilterDates.Checked = false;
            LoadHistory();
        }

        // Візити (записи на прийом) вибраного пацієнта
        private void LoadVisits(int patientId)
        {
            UiHelper.FillCombo(cbVisit,
                "SELECT id, CONCAT(DATE_FORMAT(appointment_date, '%d.%m.%Y'), ' ', TIME_FORMAT(start_time, '%H:%i'), " +
                "' — ', IFNULL(reason, '')) AS visit_name " +
                "FROM appointments WHERE patient_id = @pid AND status <> 'Скасовано' " +
                "ORDER BY appointment_date DESC, start_time DESC",
                "visit_name", "id", Database.P("@pid", patientId));
            if (cbVisit.Items.Count > 0)
                cbVisit.SelectedIndex = 0;
        }

        private void cbPatient_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading)
                return;
            try
            {
                LoadVisits(UiHelper.GetId(cbPatient));
                if (UiHelper.GetId(cbPatient) > 0 && cbVisit.Items.Count == 0)
                    UiHelper.ShowWarning("У пацієнта немає жодного візиту.\nСпочатку створіть запис на прийом.");
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        // При виборі послуги підставляємо її ціну з прайсу
        private void cbService_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading || cbService.SelectedIndex < 0)
                return;
            DataRowView service = (DataRowView)cbService.SelectedItem;
            numCost.Value = Convert.ToDecimal(service["price"]);
        }

        private void dgvHistory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            ShowRecord(UiHelper.GetSelectedId(dgvHistory));
        }

        private void ShowRecord(int id)
        {
            try
            {
                DataTable table = Database.GetTable("SELECT * FROM treatment_history WHERE id = @id", Database.P("@id", id));
                if (table.Rows.Count == 0)
                    return;

                DataRow row = table.Rows[0];
                loading = true;
                selectedRecordId = id;
                cbPatient.SelectedValue = row["patient_id"];
                LoadVisits(Convert.ToInt32(row["patient_id"]));
                cbVisit.SelectedValue = row["appointment_id"];
                cbDoctor.SelectedValue = row["doctor_id"];
                cbTooth.SelectedItem = row["tooth_number"].ToString();
                dtpProcedureDate.Value = Convert.ToDateTime(row["procedure_date"]);
                cbService.SelectedValue = row["service_id"];
                numCost.Value = Convert.ToDecimal(row["cost"]);
                txtDescription.Text = UiHelper.Str(row["description"]);
                txtNotes.Text = UiHelper.Str(row["notes"]);
                cbNewState.SelectedIndex = 0;
                groupRecord.Text = "Запис про лікування (редагування)";
                errorProvider.Clear();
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

        private void ClearFields()
        {
            loading = true;
            selectedRecordId = 0;
            cbPatient.SelectedIndex = -1;
            cbVisit.DataSource = null;
            if (!Session.IsDentist)
                cbDoctor.SelectedIndex = cbDoctor.Items.Count > 0 ? 0 : -1;
            else
                cbDoctor.SelectedValue = Session.UserId;
            cbTooth.SelectedIndex = -1;
            dtpProcedureDate.Value = DateTime.Today;
            cbService.SelectedIndex = -1;
            numCost.Value = 0;
            txtDescription.Clear();
            txtNotes.Clear();
            cbNewState.SelectedIndex = 0;
            groupRecord.Text = "Запис про лікування (новий)";
            errorProvider.Clear();
            loading = false;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearFields();
            dgvHistory.ClearSelection();
        }

        private bool ValidateFields()
        {
            errorProvider.Clear();
            bool ok = true;
            ComboBox[] required = { cbPatient, cbVisit, cbDoctor, cbService };
            foreach (ComboBox combo in required)
            {
                if (UiHelper.GetId(combo) == 0)
                {
                    errorProvider.SetError(combo, "Обов'язкове поле");
                    ok = false;
                }
            }
            if (cbTooth.SelectedIndex < 0)
            {
                errorProvider.SetError(cbTooth, "Виберіть номер зуба");
                ok = false;
            }
            if (!ok)
                UiHelper.ShowWarning("Заповніть обов'язкові поля.");
            return ok;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            int patientId = UiHelper.GetId(cbPatient);
            int tooth = int.Parse(cbTooth.SelectedItem.ToString());

            MySqlParameter[] parameters =
            {
                Database.P("@patient", patientId),
                Database.P("@doctor", UiHelper.GetId(cbDoctor)),
                Database.P("@visit", UiHelper.GetId(cbVisit)),
                Database.P("@tooth", tooth),
                Database.P("@date", dtpProcedureDate.Value.Date),
                Database.P("@service", UiHelper.GetId(cbService)),
                Database.P("@description", UiHelper.NullIfEmpty(txtDescription.Text)),
                Database.P("@cost", numCost.Value),
                Database.P("@notes", UiHelper.NullIfEmpty(txtNotes.Text)),
                Database.P("@id", selectedRecordId)
            };

            try
            {
                if (selectedRecordId == 0)
                {
                    selectedRecordId = Database.Insert(
                        "INSERT INTO treatment_history (patient_id, doctor_id, appointment_id, tooth_number, procedure_date, " +
                        "service_id, description, cost, notes) " +
                        "VALUES (@patient, @doctor, @visit, @tooth, @date, @service, @description, @cost, @notes)", parameters);
                }
                else
                {
                    Database.Execute(
                        "UPDATE treatment_history SET patient_id = @patient, doctor_id = @doctor, appointment_id = @visit, " +
                        "tooth_number = @tooth, procedure_date = @date, service_id = @service, description = @description, " +
                        "cost = @cost, notes = @notes WHERE id = @id", parameters);
                }

                // За бажанням лікар одразу оновлює стан зуба в одонтограмі
                if (cbNewState.SelectedIndex > 0)
                {
                    Database.Execute(
                        "INSERT INTO teeth (patient_id, tooth_number, state) VALUES (@pid, @tooth, @state) " +
                        "ON DUPLICATE KEY UPDATE state = VALUES(state)",
                        Database.P("@pid", patientId),
                        Database.P("@tooth", tooth),
                        Database.P("@state", cbNewState.SelectedItem.ToString()));
                }

                groupRecord.Text = "Запис про лікування (редагування)";
                cbNewState.SelectedIndex = 0;
                LoadHistory();
                UiHelper.ShowInfo("Запис про лікування збережено.");
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }
    }
}
