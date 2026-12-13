using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DentalClinicPro
{
    /// <summary>
    /// Довідник послуг клініки (прайс). Послуги не видаляються, а деактивуються,
    /// щоб не порушити історію лікування та плани.
    /// </summary>
    public partial class ServicesForm : Form
    {
        private int selectedServiceId = 0;

        public ServicesForm()
        {
            InitializeComponent();
        }

        private void ServicesForm_Load(object sender, EventArgs e)
        {
            UiHelper.StyleGrid(dgvServices);
            ClearFields();
            LoadServices();
        }

        private void LoadServices()
        {
            string search = txtSearch.Text.Trim();
            try
            {
                dgvServices.DataSource = Database.GetTable(
                    "SELECT id, name AS `Послуга`, category AS `Категорія`, description AS `Опис`, " +
                    "price AS `Ціна, грн`, IF(is_active = 1, 'Так', 'Ні') AS `Активна` " +
                    "FROM services " +
                    "WHERE (@all = 1 OR is_active = 1) AND (@search = '' OR name LIKE @like OR category LIKE @like) " +
                    "ORDER BY category, name",
                    Database.P("@all", chkShowInactive.Checked ? 1 : 0),
                    Database.P("@search", search),
                    Database.P("@like", "%" + search + "%"));
                UiHelper.HideColumns(dgvServices, "id");
                UiHelper.MoneyColumns(dgvServices, "Ціна, грн");
                UiHelper.SelectRow(dgvServices, selectedServiceId);
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        // Неактивні послуги виділяємо сірим текстом
        private void dgvServices_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvServices.Rows)
            {
                if (UiHelper.Str(row.Cells["Активна"].Value) == "Ні")
                    row.DefaultCellStyle.ForeColor = Color.Gray;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadServices();
        }

        private void chkShowInactive_CheckedChanged(object sender, EventArgs e)
        {
            LoadServices();
        }

        private void dgvServices_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int id = UiHelper.GetSelectedId(dgvServices);
            try
            {
                DataTable table = Database.GetTable("SELECT * FROM services WHERE id = @id", Database.P("@id", id));
                if (table.Rows.Count == 0)
                    return;

                DataRow row = table.Rows[0];
                selectedServiceId = id;
                txtName.Text = row["name"].ToString();
                cbCategory.Text = row["category"].ToString();
                txtDescription.Text = UiHelper.Str(row["description"]);
                numPrice.Value = Convert.ToDecimal(row["price"]);
                chkActive.Checked = Convert.ToBoolean(row["is_active"]);
                groupService.Text = "Послуга (редагування)";
                errorProvider.Clear();
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        private void ClearFields()
        {
            selectedServiceId = 0;
            txtName.Clear();
            cbCategory.Text = "";
            txtDescription.Clear();
            numPrice.Value = 0;
            chkActive.Checked = true;
            groupService.Text = "Послуга (нова)";
            errorProvider.Clear();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearFields();
            dgvServices.ClearSelection();
            txtName.Focus();
        }

        private bool ValidateFields()
        {
            errorProvider.Clear();
            bool ok = true;
            if (txtName.Text.Trim() == "")
            {
                errorProvider.SetError(txtName, "Введіть назву послуги");
                ok = false;
            }
            if (cbCategory.Text.Trim() == "")
            {
                errorProvider.SetError(cbCategory, "Вкажіть категорію");
                ok = false;
            }
            if (numPrice.Value <= 0)
            {
                errorProvider.SetError(numPrice, "Ціна має бути більшою за нуль");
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

            MySqlParameter[] parameters =
            {
                Database.P("@name", txtName.Text.Trim()),
                Database.P("@category", cbCategory.Text.Trim()),
                Database.P("@description", UiHelper.NullIfEmpty(txtDescription.Text)),
                Database.P("@price", numPrice.Value),
                Database.P("@active", chkActive.Checked ? 1 : 0),
                Database.P("@id", selectedServiceId)
            };

            try
            {
                if (selectedServiceId == 0)
                {
                    selectedServiceId = Database.Insert(
                        "INSERT INTO services (name, category, description, price, is_active) " +
                        "VALUES (@name, @category, @description, @price, @active)", parameters);
                    UiHelper.ShowInfo("Послугу додано.");
                }
                else
                {
                    // Зміна ціни не впливає на вже створені плани лікування,
                    // бо ціна копіюється в позицію плану
                    Database.Execute(
                        "UPDATE services SET name = @name, category = @category, description = @description, " +
                        "price = @price, is_active = @active WHERE id = @id", parameters);
                    UiHelper.ShowInfo("Послугу збережено.");
                }
                groupService.Text = "Послуга (редагування)";
                LoadServices();
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            if (selectedServiceId == 0)
            {
                UiHelper.ShowWarning("Виберіть послугу в таблиці.");
                return;
            }
            if (!UiHelper.Confirm("Деактивувати послугу \"" + txtName.Text + "\"?\n" +
                                  "Вона не буде доступна для нових записів, але залишиться в історії."))
                return;

            try
            {
                Database.Execute("UPDATE services SET is_active = 0 WHERE id = @id", Database.P("@id", selectedServiceId));
                chkActive.Checked = false;
                LoadServices();
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }
    }
}
