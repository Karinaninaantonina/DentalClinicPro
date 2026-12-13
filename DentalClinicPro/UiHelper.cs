using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DentalClinicPro
{
    /// <summary>
    /// Допоміжні методи для інтерфейсу: оформлення таблиць, заповнення списків,
    /// стандартні повідомлення. Винесені сюди, щоб не дублювати код у формах.
    /// </summary>
    public static class UiHelper
    {
        public static readonly Color DarkBlue = Color.FromArgb(20, 60, 110);
        public static readonly Color LightBlue = Color.FromArgb(225, 240, 252);
        public static readonly Color LightGray = Color.FromArgb(242, 244, 247);
        public static readonly Color LowStockColor = Color.FromArgb(255, 205, 210);

        // Однаковий стиль для всіх таблиць програми
        public static void StyleGrid(DataGridView grid)
        {
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = DarkBlue;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            grid.ColumnHeadersHeight = 34;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(144, 202, 249);
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.AlternatingRowsDefaultCellStyle.BackColor = LightGray;
            grid.RowTemplate.Height = 28;
        }

        // Ховає службові колонки (ідентифікатори), якщо вони є в таблиці
        public static void HideColumns(DataGridView grid, params string[] names)
        {
            foreach (string name in names)
            {
                if (grid.Columns.Contains(name))
                    grid.Columns[name].Visible = false;
            }
        }

        // Грошовий формат для колонок з цінами
        public static void MoneyColumns(DataGridView grid, params string[] names)
        {
            foreach (string name in names)
            {
                if (grid.Columns.Contains(name))
                {
                    grid.Columns[name].DefaultCellStyle.Format = "N2";
                    grid.Columns[name].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
        }

        // Заповнення ComboBox даними з SQL-запиту
        public static void FillCombo(ComboBox combo, string sql, string displayMember, string valueMember,
            params MySqlParameter[] parameters)
        {
            DataTable table = Database.GetTable(sql, parameters);
            combo.DataSource = null;
            combo.DisplayMember = displayMember;
            combo.ValueMember = valueMember;
            combo.DataSource = table;
            combo.SelectedIndex = -1;
        }

        // Список пацієнтів. Якщо withAll = true, першим пунктом буде "Усі пацієнти" (id = 0)
        public static void LoadPatients(ComboBox combo, bool withAll)
        {
            string sql = "SELECT id, CONCAT(last_name, ' ', first_name, ' ', IFNULL(middle_name, '')) AS full_name " +
                         "FROM patients ORDER BY last_name, first_name";
            DataTable table = Database.GetTable(sql);
            if (withAll)
            {
                // Додаємо перший рядок "Усі пацієнти" для фільтрації
                DataRow allRow = table.NewRow();
                allRow["id"] = 0;
                allRow["full_name"] = "— Усі пацієнти —";
                table.Rows.InsertAt(allRow, 0);
            }
            combo.DataSource = null;
            combo.DisplayMember = "full_name";
            combo.ValueMember = "id";
            combo.DataSource = table;
            combo.SelectedIndex = withAll ? 0 : -1;
        }

        // Список лікарів (користувачі з роллю "Стоматолог")
        public static void LoadDoctors(ComboBox combo)
        {
            FillCombo(combo, "SELECT id, full_name FROM users WHERE role = @role AND is_active = 1 ORDER BY full_name",
                "full_name", "id", Database.P("@role", Session.RoleDentist));

            // Якщо в програму увійшов стоматолог, одразу вибираємо його
            if (Session.IsDentist)
                combo.SelectedValue = Session.UserId;
        }

        // Повертає id вибраного елемента ComboBox або 0, якщо нічого не вибрано
        public static int GetId(ComboBox combo)
        {
            if (combo.SelectedValue == null || combo.SelectedValue == DBNull.Value)
                return 0;
            int id;
            int.TryParse(combo.SelectedValue.ToString(), out id);
            return id;
        }

        // id з виділеного рядка таблиці (колонка "id") або 0
        public static int GetSelectedId(DataGridView grid)
        {
            if (grid.CurrentRow == null || !grid.Columns.Contains("id"))
                return 0;
            return Convert.ToInt32(grid.CurrentRow.Cells["id"].Value);
        }

        // Виділення рядка таблиці за id (наприклад, після оновлення даних)
        public static void SelectRow(DataGridView grid, int id)
        {
            grid.ClearSelection();
            if (id == 0 || !grid.Columns.Contains("id"))
                return;
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (Convert.ToInt32(row.Cells["id"].Value) == id)
                {
                    row.Selected = true;
                    grid.CurrentCell = row.Cells[grid.Columns.GetFirstColumn(DataGridViewElementStates.Visible).Index];
                    break;
                }
            }
        }

        // Перетворення значення з бази на рядок (null -> "")
        public static string Str(object value)
        {
            return value == null || value == DBNull.Value ? "" : value.ToString();
        }

        // Порожній рядок перетворюємо на NULL для бази даних
        public static object NullIfEmpty(string text)
        {
            text = text.Trim();
            return text.Length == 0 ? null : text;
        }

        public static void ShowError(string message)
        {
            MessageBox.Show(message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void ShowWarning(string message)
        {
            MessageBox.Show(message, "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void ShowInfo(string message)
        {
            MessageBox.Show(message, "Dental Clinic Pro", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool Confirm(string message)
        {
            return MessageBox.Show(message, "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                   == DialogResult.Yes;
        }

        // Зрозуміле повідомлення про помилку бази даних
        public static void ShowDbError(Exception ex)
        {
            MySqlException mysqlError = ex as MySqlException;
            if (mysqlError != null && (mysqlError.Number == 1042 || mysqlError.Number == 0))
            {
                ShowError("Не вдалося підключитися до бази даних MySQL.\n\n" +
                          "Перевірте, чи запущено MySQL у панелі XAMPP та чи правильний рядок підключення в App.config.\n\n" +
                          "Деталі: " + ex.Message);
            }
            else if (mysqlError != null && mysqlError.Number == 1153)
            {
                ShowError("Файл завеликий для поточних налаштувань сервера MySQL (max_allowed_packet).\n" +
                          "Збільште max_allowed_packet у файлі my.ini (див. README).");
            }
            else
            {
                ShowError("Помилка роботи з базою даних:\n" + ex.Message);
            }
        }
    }
}
