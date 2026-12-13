using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DentalClinicPro
{
    /// <summary>
    /// Картка пацієнта: особисті дані, медична інформація, останні процедури та записи.
    /// </summary>
    public partial class PatientCardForm : Form
    {
        private readonly int patientId;

        // Конструктор без параметрів потрібен для Windows Forms Designer
        public PatientCardForm() : this(0)
        {
        }

        public PatientCardForm(int patientId)
        {
            InitializeComponent();
            this.patientId = patientId;
        }

        private void PatientCardForm_Load(object sender, EventArgs e)
        {
            if (patientId == 0)
                return;

            try
            {
                BuildCard();
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        private void BuildCard()
        {
            DataTable patient = Database.GetTable("SELECT * FROM patients WHERE id = @id", Database.P("@id", patientId));
            if (patient.Rows.Count == 0)
                return;
            DataRow p = patient.Rows[0];

            DateTime birth = Convert.ToDateTime(p["birth_date"]);
            int age = DateTime.Today.Year - birth.Year;
            if (birth.Date > DateTime.Today.AddYears(-age))
                age--;

            rtbCard.Clear();
            AddTitle(p["last_name"] + " " + p["first_name"] + " " + UiHelper.Str(p["middle_name"]));
            AddLine("Дата народження", birth.ToString("dd.MM.yyyy") + " (" + age + " р.)");
            AddLine("Телефон", UiHelper.Str(p["phone"]));
            AddLine("Електронна пошта", UiHelper.Str(p["email"]));
            AddLine("Адреса", UiHelper.Str(p["address"]));

            AddHeader("Медична інформація");
            AddLine("Алергії", UiHelper.Str(p["allergies"]));
            AddLine("Медичні примітки", UiHelper.Str(p["medical_notes"]));

            AddHeader("Останні процедури");
            DataTable history = Database.GetTable(
                "SELECT th.procedure_date, th.tooth_number, s.name, th.cost FROM treatment_history th " +
                "JOIN services s ON s.id = th.service_id WHERE th.patient_id = @id " +
                "ORDER BY th.procedure_date DESC, th.id DESC LIMIT 10", Database.P("@id", patientId));
            if (history.Rows.Count == 0)
                AddText("Процедур ще немає.\n");
            foreach (DataRow row in history.Rows)
            {
                AddText(Convert.ToDateTime(row["procedure_date"]).ToString("dd.MM.yyyy") + " — зуб " +
                        row["tooth_number"] + " — " + row["name"] + " — " +
                        Convert.ToDecimal(row["cost"]).ToString("N2") + " грн\n");
            }

            AddHeader("Майбутні записи на прийом");
            DataTable visits = Database.GetTable(
                "SELECT appointment_date, start_time, reason FROM appointments " +
                "WHERE patient_id = @id AND appointment_date >= CURDATE() AND status = 'Заплановано' " +
                "ORDER BY appointment_date, start_time", Database.P("@id", patientId));
            if (visits.Rows.Count == 0)
                AddText("Запланованих записів немає.\n");
            foreach (DataRow row in visits.Rows)
            {
                TimeSpan time = (TimeSpan)row["start_time"];
                AddText(Convert.ToDateTime(row["appointment_date"]).ToString("dd.MM.yyyy") + " о " +
                        time.ToString(@"hh\:mm") + " — " + UiHelper.Str(row["reason"]) + "\n");
            }

            AddHeader("Плани лікування");
            DataTable plans = Database.GetTable(
                "SELECT title, status FROM treatment_plans WHERE patient_id = @id ORDER BY created_at DESC",
                Database.P("@id", patientId));
            if (plans.Rows.Count == 0)
                AddText("Планів лікування немає.\n");
            foreach (DataRow row in plans.Rows)
                AddText(row["title"] + " — " + row["status"] + "\n");

            rtbCard.SelectionStart = 0;
        }

        // --- Методи для форматованого виводу в RichTextBox ---

        private void AddTitle(string text)
        {
            rtbCard.SelectionFont = new Font("Segoe UI", 16F, FontStyle.Bold);
            rtbCard.SelectionColor = UiHelper.DarkBlue;
            rtbCard.AppendText(text + "\n\n");
        }

        private void AddHeader(string text)
        {
            rtbCard.SelectionFont = new Font("Segoe UI", 12F, FontStyle.Bold);
            rtbCard.SelectionColor = UiHelper.DarkBlue;
            rtbCard.AppendText("\n" + text + "\n");
        }

        private void AddLine(string caption, string value)
        {
            rtbCard.SelectionFont = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            rtbCard.SelectionColor = Color.Black;
            rtbCard.AppendText(caption + ": ");
            AddText((value == "" ? "—" : value) + "\n");
        }

        private void AddText(string text)
        {
            rtbCard.SelectionFont = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            rtbCard.SelectionColor = Color.Black;
            rtbCard.AppendText(text);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
