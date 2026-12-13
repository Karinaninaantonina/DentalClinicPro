using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DentalClinicPro
{
    /// <summary>
    /// Облік пацієнтів: додавання, редагування, видалення, пошук, картка пацієнта.
    /// </summary>
    public partial class PatientsForm : Form
    {
        private int selectedPatientId = 0;   // 0 означає новий пацієнт

        public PatientsForm()
        {
            InitializeComponent();
        }

        private void PatientsForm_Load(object sender, EventArgs e)
        {
            UiHelper.StyleGrid(dgvPatients);
            ClearFields();
            LoadPatients();
        }

        // Завантаження списку пацієнтів з урахуванням пошуку
        private void LoadPatients()
        {
            string search = txtSearch.Text.Trim();
            string sql =
                "SELECT id, CONCAT(last_name, ' ', first_name, ' ', IFNULL(middle_name, '')) AS `ПІБ`, " +
                "DATE_FORMAT(birth_date, '%d.%m.%Y') AS `Дата народження`, phone AS `Телефон`, " +
                "email AS `Email`, allergies AS `Алергії` " +
                "FROM patients " +
                "WHERE @search = '' OR CONCAT_WS(' ', last_name, first_name, middle_name) LIKE @like OR phone LIKE @like " +
                "ORDER BY last_name, first_name";
            try
            {
                dgvPatients.DataSource = Database.GetTable(sql,
                    Database.P("@search", search),
                    Database.P("@like", "%" + search + "%"));
                UiHelper.HideColumns(dgvPatients, "id");
                UiHelper.SelectRow(dgvPatients, selectedPatientId);
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadPatients();
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoadPatients();
                e.SuppressKeyPress = true;
            }
        }

        private void btnResetSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadPatients();
        }

        // Вибір пацієнта в таблиці — показуємо його дані в полях праворуч
        private void dgvPatients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            ShowPatient(UiHelper.GetSelectedId(dgvPatients));
        }

        private void dgvPatients_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                OpenCard();
        }

        private void ShowPatient(int id)
        {
            try
            {
                DataTable table = Database.GetTable("SELECT * FROM patients WHERE id = @id", Database.P("@id", id));
                if (table.Rows.Count == 0)
                    return;

                DataRow row = table.Rows[0];
                selectedPatientId = id;
                txtLastName.Text = UiHelper.Str(row["last_name"]);
                txtFirstName.Text = UiHelper.Str(row["first_name"]);
                txtMiddleName.Text = UiHelper.Str(row["middle_name"]);
                dtpBirthDate.Value = Convert.ToDateTime(row["birth_date"]);
                txtPhone.Text = UiHelper.Str(row["phone"]);
                txtEmail.Text = UiHelper.Str(row["email"]);
                txtAddress.Text = UiHelper.Str(row["address"]);
                txtAllergies.Text = UiHelper.Str(row["allergies"]);
                rtbNotes.Text = UiHelper.Str(row["medical_notes"]);
                groupPatient.Text = "Дані пацієнта (редагування)";
                errorProvider.Clear();
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        private void ClearFields()
        {
            selectedPatientId = 0;
            txtLastName.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            dtpBirthDate.Value = new DateTime(1990, 1, 1);
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            txtAllergies.Clear();
            rtbNotes.Clear();
            groupPatient.Text = "Дані пацієнта (новий)";
            errorProvider.Clear();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearFields();
            dgvPatients.ClearSelection();
            txtLastName.Focus();
        }

        // Перевірка обов'язкових полів та формату телефону й пошти
        private bool ValidateFields()
        {
            errorProvider.Clear();
            bool ok = true;

            if (txtLastName.Text.Trim() == "")
            {
                errorProvider.SetError(txtLastName, "Введіть прізвище");
                ok = false;
            }
            if (txtFirstName.Text.Trim() == "")
            {
                errorProvider.SetError(txtFirstName, "Введіть ім'я");
                ok = false;
            }
            if (!Regex.IsMatch(txtPhone.Text.Trim(), @"^\+?[0-9 ()\-]{10,20}$"))
            {
                errorProvider.SetError(txtPhone, "Телефон у форматі +380501234567");
                ok = false;
            }
            if (txtEmail.Text.Trim() != "" && !Regex.IsMatch(txtEmail.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                errorProvider.SetError(txtEmail, "Неправильний формат електронної пошти");
                ok = false;
            }
            if (dtpBirthDate.Value.Date > DateTime.Today)
            {
                errorProvider.SetError(dtpBirthDate, "Дата народження не може бути в майбутньому");
                ok = false;
            }

            if (!ok)
                UiHelper.ShowWarning("Перевірте правильність заповнення полів, позначених червоним значком.");
            return ok;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            MySqlParameter[] parameters =
            {
                Database.P("@last", txtLastName.Text.Trim()),
                Database.P("@first", txtFirstName.Text.Trim()),
                Database.P("@middle", UiHelper.NullIfEmpty(txtMiddleName.Text)),
                Database.P("@birth", dtpBirthDate.Value.Date),
                Database.P("@phone", txtPhone.Text.Trim()),
                Database.P("@email", UiHelper.NullIfEmpty(txtEmail.Text)),
                Database.P("@address", UiHelper.NullIfEmpty(txtAddress.Text)),
                Database.P("@allergies", UiHelper.NullIfEmpty(txtAllergies.Text)),
                Database.P("@notes", UiHelper.NullIfEmpty(rtbNotes.Text)),
                Database.P("@id", selectedPatientId)
            };

            try
            {
                if (selectedPatientId == 0)
                {
                    selectedPatientId = Database.Insert(
                        "INSERT INTO patients (last_name, first_name, middle_name, birth_date, phone, email, address, allergies, medical_notes) " +
                        "VALUES (@last, @first, @middle, @birth, @phone, @email, @address, @allergies, @notes)", parameters);
                    UiHelper.ShowInfo("Пацієнта додано.");
                }
                else
                {
                    Database.Execute(
                        "UPDATE patients SET last_name = @last, first_name = @first, middle_name = @middle, birth_date = @birth, " +
                        "phone = @phone, email = @email, address = @address, allergies = @allergies, medical_notes = @notes " +
                        "WHERE id = @id", parameters);
                    UiHelper.ShowInfo("Дані пацієнта збережено.");
                }
                LoadPatients();
                groupPatient.Text = "Дані пацієнта (редагування)";
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        // Видалення пацієнта разом з усіма його даними (в одній транзакції)
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedPatientId == 0)
            {
                UiHelper.ShowWarning("Виберіть пацієнта в таблиці.");
                return;
            }

            string name = txtLastName.Text + " " + txtFirstName.Text;
            if (!UiHelper.Confirm("Видалити пацієнта " + name + "?\n\n" +
                                  "Разом з ним буде видалено зубну формулу, історію лікування, знімки, плани та записи на прийом."))
                return;

            try
            {
                using (MySqlConnection connection = Database.GetConnection())
                {
                    connection.Open();
                    using (MySqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // Спочатку видаляємо записи, що посилаються на візити пацієнта,
                            // потім самого пацієнта (решта видаляється каскадно)
                            string[] commands =
                            {
                                "DELETE FROM treatment_history WHERE patient_id = @id",
                                "DELETE FROM xrays WHERE patient_id = @id",
                                "DELETE FROM patients WHERE id = @id"
                            };
                            foreach (string sql in commands)
                            {
                                using (MySqlCommand command = new MySqlCommand(sql, connection, transaction))
                                {
                                    command.Parameters.AddWithValue("@id", selectedPatientId);
                                    command.ExecuteNonQuery();
                                }
                            }
                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                ClearFields();
                LoadPatients();
                UiHelper.ShowInfo("Пацієнта видалено.");
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        private void btnCard_Click(object sender, EventArgs e)
        {
            OpenCard();
        }

        private void OpenCard()
        {
            if (selectedPatientId == 0)
            {
                UiHelper.ShowWarning("Виберіть пацієнта в таблиці.");
                return;
            }
            using (PatientCardForm card = new PatientCardForm(selectedPatientId))
            {
                card.ShowDialog(this);
            }
        }
    }
}
