using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DentalClinicPro
{
    /// <summary>
    /// Облік стоматологічних матеріалів: склад, надходження, списання, історія руху.
    /// </summary>
    public partial class MaterialsForm : Form
    {
        private const string MoveIncome = "Надходження";
        private const string MoveWriteOff = "Списання";

        private int selectedMaterialId = 0;

        public MaterialsForm()
        {
            InitializeComponent();
        }

        private void MaterialsForm_Load(object sender, EventArgs e)
        {
            UiHelper.StyleGrid(dgvMaterials);
            UiHelper.StyleGrid(dgvMovements);
            ClearFields();
            try
            {
                LoadTreatments();
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
            LoadMaterials();
        }

        // ---------------- Склад ----------------

        private void LoadMaterials()
        {
            string search = txtSearch.Text.Trim();
            try
            {
                dgvMaterials.DataSource = Database.GetTable(
                    "SELECT id, name AS `Назва`, category AS `Категорія`, unit AS `Од.`, quantity AS `Кількість`, " +
                    "min_quantity AS `Мін. залишок`, purchase_price AS `Ціна, грн`, " +
                    "quantity * purchase_price AS `Вартість залишку, грн`, supplier AS `Постачальник`, " +
                    "DATE_FORMAT(expiry_date, '%d.%m.%Y') AS `Придатний до` " +
                    "FROM materials " +
                    "WHERE @search = '' OR name LIKE @like OR category LIKE @like OR supplier LIKE @like " +
                    "ORDER BY category, name",
                    Database.P("@search", search),
                    Database.P("@like", "%" + search + "%"));
                UiHelper.HideColumns(dgvMaterials, "id");
                UiHelper.MoneyColumns(dgvMaterials, "Ціна, грн", "Вартість залишку, грн");
                UiHelper.SelectRow(dgvMaterials, selectedMaterialId);

                // Загальна вартість усіх залишків на складі
                decimal total = Convert.ToDecimal(Database.GetValue(
                    "SELECT IFNULL(SUM(quantity * purchase_price), 0) FROM materials"));
                lblTotalValue.Text = "Загальна вартість залишків: " + total.ToString("N2") + " грн";
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        // Рядки з кількістю, що не перевищує мінімальний залишок, — червоні
        private void dgvMaterials_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvMaterials.Rows)
            {
                decimal quantity = Convert.ToDecimal(row.Cells["Кількість"].Value);
                decimal minimum = Convert.ToDecimal(row.Cells["Мін. залишок"].Value);
                if (quantity <= minimum)
                {
                    row.DefaultCellStyle.BackColor = UiHelper.LowStockColor;
                    row.DefaultCellStyle.ForeColor = System.Drawing.Color.DarkRed;
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadMaterials();
        }

        // Процедури з історії лікування — для прив'язки списання
        private void LoadTreatments()
        {
            UiHelper.FillCombo(cbTreatment,
                "SELECT th.id, CONCAT(DATE_FORMAT(th.procedure_date, '%d.%m.%Y'), ' — ', p.last_name, ' ', " +
                "LEFT(p.first_name, 1), '. — зуб ', th.tooth_number, ' — ', s.name) AS treatment_name " +
                "FROM treatment_history th " +
                "JOIN patients p ON p.id = th.patient_id " +
                "JOIN services s ON s.id = th.service_id " +
                "ORDER BY th.procedure_date DESC, th.id DESC LIMIT 300",
                "treatment_name", "id");
        }

        private void dgvMaterials_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            ShowMaterial(UiHelper.GetSelectedId(dgvMaterials));
        }

        private void ShowMaterial(int id)
        {
            try
            {
                DataTable table = Database.GetTable("SELECT * FROM materials WHERE id = @id", Database.P("@id", id));
                if (table.Rows.Count == 0)
                    return;

                DataRow row = table.Rows[0];
                selectedMaterialId = id;
                txtName.Text = row["name"].ToString();
                cbCategory.Text = row["category"].ToString();
                cbUnit.Text = row["unit"].ToString();
                numQuantity.Value = Convert.ToDecimal(row["quantity"]);
                numQuantity.Enabled = false;   // кількість змінюється лише через надходження/списання
                lblQuantity.Text = "Залишок";
                numMinQuantity.Value = Convert.ToDecimal(row["min_quantity"]);
                numPrice.Value = Convert.ToDecimal(row["purchase_price"]);
                txtSupplier.Text = UiHelper.Str(row["supplier"]);
                if (row["expiry_date"] == DBNull.Value)
                {
                    dtpExpiry.Checked = false;
                }
                else
                {
                    dtpExpiry.Value = Convert.ToDateTime(row["expiry_date"]);
                    dtpExpiry.Checked = true;
                }
                groupMaterial.Text = "Матеріал (редагування)";
                groupMovement.Text = "Надходження / списання: " + txtName.Text;
                errorProvider.Clear();

                if (chkOnlySelected.Checked)
                    LoadMovements();
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        private void ClearFields()
        {
            selectedMaterialId = 0;
            txtName.Clear();
            cbCategory.Text = "";
            cbUnit.Text = "шт.";
            numQuantity.Value = 0;
            numQuantity.Enabled = true;
            lblQuantity.Text = "Початкова к-сть";
            numMinQuantity.Value = 0;
            numPrice.Value = 0;
            txtSupplier.Clear();
            dtpExpiry.Value = DateTime.Today.AddYears(1);
            dtpExpiry.Checked = false;
            groupMaterial.Text = "Матеріал (новий)";
            groupMovement.Text = "Надходження / списання";
            errorProvider.Clear();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearFields();
            dgvMaterials.ClearSelection();
            txtName.Focus();
        }

        private bool ValidateFields()
        {
            errorProvider.Clear();
            bool ok = true;
            if (txtName.Text.Trim() == "")
            {
                errorProvider.SetError(txtName, "Введіть назву");
                ok = false;
            }
            if (cbCategory.Text.Trim() == "")
            {
                errorProvider.SetError(cbCategory, "Вкажіть категорію");
                ok = false;
            }
            if (cbUnit.Text.Trim() == "")
            {
                errorProvider.SetError(cbUnit, "Вкажіть одиницю виміру");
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

            object expiry = null;
            if (dtpExpiry.Checked)
                expiry = dtpExpiry.Value.Date;

            MySqlParameter[] parameters =
            {
                Database.P("@name", txtName.Text.Trim()),
                Database.P("@category", cbCategory.Text.Trim()),
                Database.P("@unit", cbUnit.Text.Trim()),
                Database.P("@quantity", numQuantity.Value),
                Database.P("@min", numMinQuantity.Value),
                Database.P("@price", numPrice.Value),
                Database.P("@supplier", UiHelper.NullIfEmpty(txtSupplier.Text)),
                Database.P("@expiry", expiry),
                Database.P("@id", selectedMaterialId)
            };

            try
            {
                if (selectedMaterialId == 0)
                {
                    selectedMaterialId = Database.Insert(
                        "INSERT INTO materials (name, category, unit, quantity, min_quantity, purchase_price, supplier, expiry_date) " +
                        "VALUES (@name, @category, @unit, @quantity, @min, @price, @supplier, @expiry)", parameters);

                    // Початкова кількість фіксується в історії як надходження
                    if (numQuantity.Value > 0)
                    {
                        Database.Execute(
                            "INSERT INTO material_movements (material_id, movement_type, quantity, user_id, comment) " +
                            "VALUES (@id, @type, @quantity, @user, 'Початковий залишок')",
                            Database.P("@id", selectedMaterialId),
                            Database.P("@type", MoveIncome),
                            Database.P("@quantity", numQuantity.Value),
                            Database.P("@user", Session.UserId));
                    }
                    UiHelper.ShowInfo("Матеріал додано.");
                }
                else
                {
                    // Кількість тут не змінюється — лише через надходження та списання
                    Database.Execute(
                        "UPDATE materials SET name = @name, category = @category, unit = @unit, min_quantity = @min, " +
                        "purchase_price = @price, supplier = @supplier, expiry_date = @expiry WHERE id = @id", parameters);
                    UiHelper.ShowInfo("Дані матеріалу збережено.");
                }

                LoadMaterials();
                ShowMaterial(selectedMaterialId);
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        // ---------------- Надходження та списання ----------------

        private bool CheckMovementInput()
        {
            if (selectedMaterialId == 0)
            {
                UiHelper.ShowWarning("Виберіть матеріал у таблиці.");
                return false;
            }
            if (numMoveQuantity.Value <= 0)
            {
                UiHelper.ShowWarning("Кількість має бути більшою за нуль.");
                return false;
            }
            return true;
        }

        private void btnIncome_Click(object sender, EventArgs e)
        {
            if (!CheckMovementInput())
                return;
            SaveMovement(MoveIncome, numMoveQuantity.Value, null);
        }

        private void btnWriteOff_Click(object sender, EventArgs e)
        {
            if (!CheckMovementInput())
                return;

            int treatmentId = UiHelper.GetId(cbTreatment);
            if (treatmentId == 0)
            {
                UiHelper.ShowWarning("Для списання виберіть процедуру, під час якої використано матеріал.");
                return;
            }
            SaveMovement(MoveWriteOff, numMoveQuantity.Value, treatmentId);
        }

        // Запис руху та зміна залишку виконуються в одній транзакції.
        // SELECT ... FOR UPDATE блокує рядок матеріалу, щоб залишок не змінився паралельно
        private void SaveMovement(string type, decimal quantity, object treatmentId)
        {
            try
            {
                using (MySqlConnection connection = Database.GetConnection())
                {
                    connection.Open();
                    using (MySqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            MySqlCommand select = new MySqlCommand(
                                "SELECT quantity FROM materials WHERE id = @id FOR UPDATE", connection, transaction);
                            select.Parameters.AddWithValue("@id", selectedMaterialId);
                            decimal current = Convert.ToDecimal(select.ExecuteScalar());

                            // Заборона від'ємного залишку
                            if (type == MoveWriteOff && quantity > current)
                            {
                                transaction.Rollback();
                                UiHelper.ShowWarning("Недостатньо матеріалу на складі.\n" +
                                                     "Доступно: " + current.ToString("N2") + ", потрібно: " + quantity.ToString("N2") + ".");
                                return;
                            }

                            MySqlCommand insert = new MySqlCommand(
                                "INSERT INTO material_movements (material_id, movement_type, quantity, treatment_id, user_id, comment) " +
                                "VALUES (@id, @type, @quantity, @treatment, @user, @comment)", connection, transaction);
                            insert.Parameters.AddWithValue("@id", selectedMaterialId);
                            insert.Parameters.AddWithValue("@type", type);
                            insert.Parameters.AddWithValue("@quantity", quantity);
                            insert.Parameters.AddWithValue("@treatment", treatmentId ?? DBNull.Value);
                            insert.Parameters.AddWithValue("@user", Session.UserId);
                            insert.Parameters.AddWithValue("@comment", UiHelper.NullIfEmpty(txtComment.Text) ?? DBNull.Value);
                            insert.ExecuteNonQuery();

                            string updateSql = type == MoveIncome
                                ? "UPDATE materials SET quantity = quantity + @quantity WHERE id = @id"
                                : "UPDATE materials SET quantity = quantity - @quantity WHERE id = @id";
                            MySqlCommand update = new MySqlCommand(updateSql, connection, transaction);
                            update.Parameters.AddWithValue("@quantity", quantity);
                            update.Parameters.AddWithValue("@id", selectedMaterialId);
                            update.ExecuteNonQuery();

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                txtComment.Clear();
                int id = selectedMaterialId;
                LoadMaterials();
                ShowMaterial(id);
                LoadMovements();
                UiHelper.ShowInfo(type + " збережено.");
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        // ---------------- Історія руху ----------------

        private void LoadMovements()
        {
            int materialId = chkOnlySelected.Checked ? selectedMaterialId : 0;
            try
            {
                dgvMovements.DataSource = Database.GetTable(
                    "SELECT DATE_FORMAT(m.movement_date, '%d.%m.%Y %H:%i') AS `Дата`, mat.name AS `Матеріал`, " +
                    "m.movement_type AS `Операція`, m.quantity AS `Кількість`, mat.unit AS `Од.`, " +
                    "IFNULL(CONCAT(DATE_FORMAT(th.procedure_date, '%d.%m.%Y'), ' — ', p.last_name, ' — зуб ', " +
                    "th.tooth_number, ' — ', s.name), '') AS `Процедура`, " +
                    "u.full_name AS `Користувач`, m.comment AS `Коментар` " +
                    "FROM material_movements m " +
                    "JOIN materials mat ON mat.id = m.material_id " +
                    "JOIN users u ON u.id = m.user_id " +
                    "LEFT JOIN treatment_history th ON th.id = m.treatment_id " +
                    "LEFT JOIN patients p ON p.id = th.patient_id " +
                    "LEFT JOIN services s ON s.id = th.service_id " +
                    "WHERE @mid = 0 OR m.material_id = @mid " +
                    "ORDER BY m.movement_date DESC, m.id DESC",
                    Database.P("@mid", materialId));
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        private void tabMaterials_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabMaterials.SelectedTab == tabHistory)
                LoadMovements();
        }

        private void chkOnlySelected_CheckedChanged(object sender, EventArgs e)
        {
            LoadMovements();
        }

        private void btnRefreshHistory_Click(object sender, EventArgs e)
        {
            LoadMovements();
        }
    }
}
