using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DentalClinicPro
{
    /// <summary>
    /// Інтерактивна зубна формула (одонтограма) з 32 кнопок за системою FDI.
    /// </summary>
    public partial class OdontogramForm : Form
    {
        // Масив кнопок зубів: 0-15 — верхня щелепа, 16-31 — нижня
        private Button[] toothButtons = new Button[32];

        // Стани та примітки зубів вибраного пацієнта (ключ — номер зуба)
        private Dictionary<int, string> toothStates = new Dictionary<int, string>();
        private Dictionary<int, string> toothNotes = new Dictionary<int, string>();

        private int selectedTooth = 0;
        private bool loading = false;

        public OdontogramForm()
        {
            InitializeComponent();
        }

        private void OdontogramForm_Load(object sender, EventArgs e)
        {
            UiHelper.StyleGrid(dgvToothHistory);
            CreateToothButtons();
            groupTooth.Enabled = false;

            try
            {
                loading = true;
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

        // Динамічне створення 32 кнопок: два ряди по 16 зубів, чотири квадранти
        private void CreateToothButtons()
        {
            const int buttonWidth = 38;
            const int buttonHeight = 58;
            const int step = 42;           // ширина кнопки + відступ
            const int quadrantGap = 16;    // відступ між лівою та правою половиною

            for (int i = 0; i < 32; i++)
            {
                int row = i / 16;          // 0 — верхня щелепа, 1 — нижня
                int column = i % 16;
                int number = row == 0 ? ToothStates.UpperTeeth[column] : ToothStates.LowerTeeth[column];

                Button button = new Button();
                button.Text = number.ToString();
                button.Tag = number;
                button.Size = new Size(buttonWidth, buttonHeight);
                button.Left = 10 + column * step + (column >= 8 ? quadrantGap : 0);
                button.Top = row == 0 ? 8 : 84;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderColor = UiHelper.DarkBlue;
                button.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
                button.Cursor = Cursors.Hand;
                button.Click += ToothButton_Click;

                panelTeeth.Controls.Add(button);
                toothButtons[i] = button;
            }
            ColorButtons();
        }

        // Вибір пацієнта — завантажуємо стани його зубів
        private void cbPatient_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading)
                return;

            selectedTooth = 0;
            ClearToothDetails();
            LoadTeeth();
        }

        // Читання станів зубів з бази даних
        private void LoadTeeth()
        {
            toothStates.Clear();
            toothNotes.Clear();

            int patientId = UiHelper.GetId(cbPatient);
            if (patientId > 0)
            {
                try
                {
                    DataTable table = Database.GetTable(
                        "SELECT tooth_number, state, notes FROM teeth WHERE patient_id = @pid",
                        Database.P("@pid", patientId));

                    foreach (DataRow row in table.Rows)
                    {
                        int number = Convert.ToInt32(row["tooth_number"]);
                        toothStates[number] = row["state"].ToString();
                        toothNotes[number] = UiHelper.Str(row["notes"]);
                    }
                }
                catch (Exception ex)
                {
                    UiHelper.ShowDbError(ex);
                }
            }
            ColorButtons();
        }

        // Фарбування кнопок відповідно до станів
        private void ColorButtons()
        {
            foreach (Button button in toothButtons)
            {
                string state = GetState((int)button.Tag);
                button.BackColor = ToothStates.GetColor(state);
                button.ForeColor = ToothStates.GetTextColor(state);
                button.FlatAppearance.BorderSize = (int)button.Tag == selectedTooth ? 4 : 1;
            }
        }

        // Якщо запису в базі немає, зуб вважається не обстеженим
        private string GetState(int toothNumber)
        {
            return toothStates.ContainsKey(toothNumber) ? toothStates[toothNumber] : ToothStates.NotExamined;
        }

        // Натискання на зуб — показуємо його дані праворуч
        private void ToothButton_Click(object sender, EventArgs e)
        {
            if (UiHelper.GetId(cbPatient) == 0)
            {
                UiHelper.ShowWarning("Спочатку виберіть пацієнта.");
                return;
            }

            Button button = (Button)sender;
            selectedTooth = (int)button.Tag;
            ColorButtons();
            ShowToothDetails();
        }

        private void ShowToothDetails()
        {
            string state = GetState(selectedTooth);
            groupTooth.Enabled = true;
            lblToothNumber.Text = "Зуб № " + selectedTooth;
            lblCurrentState.Text = "Поточний стан: " + state;
            cbState.SelectedItem = state;
            txtToothNotes.Text = toothNotes.ContainsKey(selectedTooth) ? toothNotes[selectedTooth] : "";
            LoadToothHistory();
        }

        private void ClearToothDetails()
        {
            groupTooth.Enabled = false;
            lblToothNumber.Text = "Зуб не вибрано";
            lblCurrentState.Text = "Поточний стан: —";
            cbState.SelectedIndex = -1;
            txtToothNotes.Clear();
            dgvToothHistory.DataSource = null;
        }

        // Історія лікування вибраного зуба
        private void LoadToothHistory()
        {
            try
            {
                dgvToothHistory.DataSource = Database.GetTable(
                    "SELECT DATE_FORMAT(th.procedure_date, '%d.%m.%Y') AS `Дата`, s.name AS `Послуга`, " +
                    "th.description AS `Опис`, u.full_name AS `Лікар` " +
                    "FROM treatment_history th " +
                    "JOIN services s ON s.id = th.service_id " +
                    "JOIN users u ON u.id = th.doctor_id " +
                    "WHERE th.patient_id = @pid AND th.tooth_number = @tooth " +
                    "ORDER BY th.procedure_date DESC, th.id DESC",
                    Database.P("@pid", UiHelper.GetId(cbPatient)),
                    Database.P("@tooth", selectedTooth));
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        // Збереження стану зуба: новий запис або оновлення існуючого
        private void btnSaveTooth_Click(object sender, EventArgs e)
        {
            int patientId = UiHelper.GetId(cbPatient);
            if (patientId == 0 || selectedTooth == 0)
            {
                UiHelper.ShowWarning("Виберіть пацієнта та зуб.");
                return;
            }
            if (cbState.SelectedIndex < 0)
            {
                UiHelper.ShowWarning("Виберіть стан зуба.");
                return;
            }

            string state = cbState.SelectedItem.ToString();
            string notes = txtToothNotes.Text.Trim();

            try
            {
                // Унікальний ключ (patient_id, tooth_number) дозволяє використати ON DUPLICATE KEY UPDATE
                Database.Execute(
                    "INSERT INTO teeth (patient_id, tooth_number, state, notes) VALUES (@pid, @tooth, @state, @notes) " +
                    "ON DUPLICATE KEY UPDATE state = VALUES(state), notes = VALUES(notes)",
                    Database.P("@pid", patientId),
                    Database.P("@tooth", selectedTooth),
                    Database.P("@state", state),
                    Database.P("@notes", UiHelper.NullIfEmpty(notes)));

                toothStates[selectedTooth] = state;
                toothNotes[selectedTooth] = notes;
                ColorButtons();
                lblCurrentState.Text = "Поточний стан: " + state;
                UiHelper.ShowInfo("Стан зуба № " + selectedTooth + " збережено.");
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }
    }
}
