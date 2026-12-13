using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DentalClinicPro
{
    /// <summary>
    /// Головна форма: бічне меню та робоча область, у якій відкриваються модулі.
    /// </summary>
    public partial class MainForm : Form
    {
        private Form currentForm;          // форма модуля, відкрита в робочій області
        private Button activeButton;       // підсвічена кнопка меню

        // true, якщо користувач натиснув "Змінити користувача"
        public bool LogoutRequested { get; private set; }

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            UiHelper.StyleGrid(dgvLowMaterials);
            lblStatusUser.Text = "Користувач: " + Session.FullName;
            lblStatusRole.Text = "Роль: " + Session.Role;
            lblStatusDate.Text = DateTime.Today.ToString("dd.MM.yyyy");
            lblWelcome.Text = "Вітаємо, " + Session.FullName + "!";

            ApplyRole();
            ShowHome();
        }

        // Стоматолог не має доступу до матеріалів, послуг та запису на прийом
        private void ApplyRole()
        {
            bool admin = Session.IsAdmin;
            btnMaterials.Visible = admin;
            btnServices.Visible = admin;
            btnAppointments.Visible = admin;
        }

        // ---------------- Головна сторінка ----------------

        private void ShowHome()
        {
            CloseCurrentForm();
            panelHome.Visible = true;
            SetActiveButton(btnHome);
            LoadDashboard();
        }

        // Підрахунок показників для головної сторінки
        private void LoadDashboard()
        {
            try
            {
                lblCardPatientsValue.Text = Database.GetValue("SELECT COUNT(*) FROM patients").ToString();

                lblCardTodayValue.Text = Database.GetValue(
                    "SELECT COUNT(*) FROM appointments WHERE appointment_date = CURDATE() AND status <> 'Скасовано'").ToString();

                lblCardPlansValue.Text = Database.GetValue(
                    "SELECT COUNT(*) FROM treatment_plans WHERE status IN ('Заплановано', 'У процесі')").ToString();

                DataTable low = Database.GetTable(
                    "SELECT name AS `Матеріал`, category AS `Категорія`, quantity AS `Залишок`, " +
                    "min_quantity AS `Мінімальний залишок`, unit AS `Од. виміру`, supplier AS `Постачальник` " +
                    "FROM materials WHERE quantity <= min_quantity ORDER BY name");
                dgvLowMaterials.DataSource = low;
                lblCardMaterialsValue.Text = low.Rows.Count.ToString();

                lblStatusDb.Text = "База даних: підключено";
            }
            catch (Exception ex)
            {
                lblStatusDb.Text = "База даних: немає підключення";
                UiHelper.ShowDbError(ex);
            }
        }

        // ---------------- Відкриття модулів ----------------

        // Відкриває форму модуля всередині робочої області
        private void OpenForm(Form form, Button menuButton)
        {
            CloseCurrentForm();
            panelHome.Visible = false;

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panelContent.Controls.Add(form);
            form.Show();
            form.BringToFront();

            currentForm = form;
            SetActiveButton(menuButton);
        }

        private void CloseCurrentForm()
        {
            if (currentForm != null)
            {
                currentForm.Close();
                currentForm.Dispose();
                currentForm = null;
            }
        }

        // Підсвічування вибраного пункту меню
        private void SetActiveButton(Button button)
        {
            if (activeButton != null)
                activeButton.BackColor = UiHelper.DarkBlue;
            activeButton = button;
            activeButton.BackColor = Color.FromArgb(52, 110, 180);
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            ShowHome();
        }

        private void btnPatients_Click(object sender, EventArgs e)
        {
            OpenForm(new PatientsForm(), btnPatients);
        }

        private void btnOdontogram_Click(object sender, EventArgs e)
        {
            OpenForm(new OdontogramForm(), btnOdontogram);
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            OpenForm(new TreatmentHistoryForm(), btnHistory);
        }

        private void btnXRays_Click(object sender, EventArgs e)
        {
            OpenForm(new XRayForm(), btnXRays);
        }

        private void btnPlans_Click(object sender, EventArgs e)
        {
            OpenForm(new TreatmentPlanForm(), btnPlans);
        }

        private void btnMaterials_Click(object sender, EventArgs e)
        {
            OpenForm(new MaterialsForm(), btnMaterials);
        }

        private void btnServices_Click(object sender, EventArgs e)
        {
            OpenForm(new ServicesForm(), btnServices);
        }

        private void btnAppointments_Click(object sender, EventArgs e)
        {
            OpenForm(new AppointmentsForm(), btnAppointments);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void menuLogout_Click(object sender, EventArgs e)
        {
            if (UiHelper.Confirm("Завершити роботу поточного користувача?"))
            {
                LogoutRequested = true;
                Close();
            }
        }

        private void menuAbout_Click(object sender, EventArgs e)
        {
            UiHelper.ShowInfo("Dental Clinic Pro\n" +
                              "Інформаційна система стоматологічної клініки.\n\n" +
                              "Курсовий проєкт. C#, Windows Forms (.NET Framework 4.8), MySQL.\n" +
                              "Навчальна програма для демонстрації — не призначена для роботи з реальними медичними даними.");
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!LogoutRequested && e.CloseReason == CloseReason.UserClosing &&
                !UiHelper.Confirm("Вийти з програми?"))
            {
                e.Cancel = true;
                return;
            }
            CloseCurrentForm();
        }
    }
}
