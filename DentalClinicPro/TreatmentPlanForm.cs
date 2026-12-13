using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DentalClinicPro
{
    /// <summary>
    /// Комплексний план лікування: план -> етапи -> позиції (послуги).
    /// Вартість рахується автоматично для позиції, етапу та всього плану.
    /// </summary>
    public partial class TreatmentPlanForm : Form
    {
        private const string StatusPlanned = "Заплановано";

        private int planId = 0;
        private int stageId = 0;
        private int itemId = 0;
        private bool loading = false;

        public TreatmentPlanForm()
        {
            InitializeComponent();
        }

        private void TreatmentPlanForm_Load(object sender, EventArgs e)
        {
            UiHelper.StyleGrid(dgvPlans);
            UiHelper.StyleGrid(dgvStages);
            UiHelper.StyleGrid(dgvItems);

            loading = true;
            try
            {
                UiHelper.LoadPatients(cbPatient, false);
                UiHelper.LoadDoctors(cbPlanDoctor);
                UiHelper.FillCombo(cbService,
                    "SELECT id, name, price FROM services WHERE is_active = 1 ORDER BY category, name", "name", "id");
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
            finally
            {
                loading = false;
            }

            ClearPlanFields();
            UpdateSections();
        }

        // Дозволяємо редагувати етапи лише після вибору плану, позиції — після вибору етапу
        private void UpdateSections()
        {
            groupPlans.Enabled = UiHelper.GetId(cbPatient) > 0;
            groupStages.Enabled = planId > 0;
            groupItems.Enabled = stageId > 0;
            btnExport.Enabled = planId > 0;
        }

        // ======================= ПЛАНИ =======================

        private void cbPatient_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading)
                return;
            ClearPlanFields();
            LoadPlans();
        }

        private void LoadPlans()
        {
            try
            {
                dgvPlans.DataSource = Database.GetTable(
                    "SELECT p.id, p.title AS `План`, DATE_FORMAT(p.created_at, '%d.%m.%Y') AS `Створено`, " +
                    "u.full_name AS `Лікар`, p.status AS `Статус`, " +
                    "(SELECT IFNULL(SUM(i.quantity * i.unit_price), 0) FROM treatment_items i " +
                    " JOIN treatment_stages s ON s.id = i.stage_id WHERE s.plan_id = p.id) AS `Вартість, грн` " +
                    "FROM treatment_plans p JOIN users u ON u.id = p.doctor_id " +
                    "WHERE p.patient_id = @pid ORDER BY p.created_at DESC, p.id DESC",
                    Database.P("@pid", UiHelper.GetId(cbPatient)));
                UiHelper.HideColumns(dgvPlans, "id");
                UiHelper.MoneyColumns(dgvPlans, "Вартість, грн");
                UiHelper.SelectRow(dgvPlans, planId);
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
            UpdateSections();
        }

        private void dgvPlans_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            ShowPlan(UiHelper.GetSelectedId(dgvPlans));
        }

        private void ShowPlan(int id)
        {
            try
            {
                DataTable table = Database.GetTable("SELECT * FROM treatment_plans WHERE id = @id", Database.P("@id", id));
                if (table.Rows.Count == 0)
                    return;
                DataRow row = table.Rows[0];
                planId = id;
                txtPlanTitle.Text = row["title"].ToString();
                cbPlanDoctor.SelectedValue = row["doctor_id"];
                cbPlanStatus.SelectedItem = row["status"].ToString();
                groupPlans.Text = "1. Плани лікування пацієнта — вибрано: " + txtPlanTitle.Text;

                ClearStageFields();
                LoadStages();
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        private void ClearPlanFields()
        {
            planId = 0;
            txtPlanTitle.Clear();
            if (Session.IsDentist)
                cbPlanDoctor.SelectedValue = Session.UserId;
            else
                cbPlanDoctor.SelectedIndex = cbPlanDoctor.Items.Count > 0 ? 0 : -1;
            cbPlanStatus.SelectedItem = StatusPlanned;
            groupPlans.Text = "1. Плани лікування пацієнта";
            dgvPlans.ClearSelection();
            ClearStageFields();
            dgvStages.DataSource = null;
            UpdateTotals();
        }

        private void btnNewPlan_Click(object sender, EventArgs e)
        {
            ClearPlanFields();
            txtPlanTitle.Focus();
        }

        private void btnSavePlan_Click(object sender, EventArgs e)
        {
            if (txtPlanTitle.Text.Trim() == "" || UiHelper.GetId(cbPlanDoctor) == 0 || cbPlanStatus.SelectedIndex < 0)
            {
                UiHelper.ShowWarning("Вкажіть назву плану, лікаря та статус.");
                return;
            }

            MySqlParameter[] parameters =
            {
                Database.P("@patient", UiHelper.GetId(cbPatient)),
                Database.P("@doctor", UiHelper.GetId(cbPlanDoctor)),
                Database.P("@title", txtPlanTitle.Text.Trim()),
                Database.P("@status", cbPlanStatus.SelectedItem.ToString()),
                Database.P("@id", planId)
            };

            try
            {
                if (planId == 0)
                {
                    planId = Database.Insert(
                        "INSERT INTO treatment_plans (patient_id, doctor_id, title, created_at, status) " +
                        "VALUES (@patient, @doctor, @title, CURDATE(), @status)", parameters);
                }
                else
                {
                    Database.Execute(
                        "UPDATE treatment_plans SET doctor_id = @doctor, title = @title, status = @status WHERE id = @id",
                        parameters);
                }
                LoadPlans();
                ShowPlan(planId);
                UiHelper.ShowInfo("План лікування збережено. Тепер можна додати етапи.");
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        private void btnDeletePlan_Click(object sender, EventArgs e)
        {
            if (planId == 0)
            {
                UiHelper.ShowWarning("Виберіть план у таблиці.");
                return;
            }
            if (!UiHelper.Confirm("Видалити план \"" + txtPlanTitle.Text + "\" разом з усіма етапами та послугами?"))
                return;

            try
            {
                // Етапи та позиції видаляються каскадно (ON DELETE CASCADE)
                Database.Execute("DELETE FROM treatment_plans WHERE id = @id", Database.P("@id", planId));
                ClearPlanFields();
                LoadPlans();
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        // ======================= ЕТАПИ =======================

        private void LoadStages()
        {
            try
            {
                dgvStages.DataSource = Database.GetTable(
                    "SELECT s.id, s.stage_number AS `№`, s.name AS `Етап`, DATE_FORMAT(s.planned_date, '%d.%m.%Y') AS `Дата`, " +
                    "s.status AS `Статус`, IFNULL(SUM(i.quantity * i.unit_price), 0) AS `Вартість етапу, грн` " +
                    "FROM treatment_stages s LEFT JOIN treatment_items i ON i.stage_id = s.id " +
                    "WHERE s.plan_id = @plan " +
                    "GROUP BY s.id, s.stage_number, s.name, s.planned_date, s.status " +
                    "ORDER BY s.stage_number",
                    Database.P("@plan", planId));
                UiHelper.HideColumns(dgvStages, "id");
                UiHelper.MoneyColumns(dgvStages, "Вартість етапу, грн");
                if (dgvStages.Columns.Contains("№"))
                    dgvStages.Columns["№"].FillWeight = 25;
                UiHelper.SelectRow(dgvStages, stageId);
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
            UpdateTotals();
            UpdateSections();
        }

        private void dgvStages_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            ShowStage(UiHelper.GetSelectedId(dgvStages));
        }

        private void ShowStage(int id)
        {
            try
            {
                DataTable table = Database.GetTable("SELECT * FROM treatment_stages WHERE id = @id", Database.P("@id", id));
                if (table.Rows.Count == 0)
                    return;
                DataRow row = table.Rows[0];
                stageId = id;
                numStageNumber.Value = Convert.ToDecimal(row["stage_number"]);
                txtStageName.Text = row["name"].ToString();
                dtpStageDate.Value = Convert.ToDateTime(row["planned_date"]);
                cbStageStatus.SelectedItem = row["status"].ToString();
                txtStageDescription.Text = UiHelper.Str(row["description"]);
                groupStages.Text = "2. Етапи вибраного плану — вибрано: етап " + row["stage_number"];

                ClearItemFields();
                LoadItems();
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        private void ClearStageFields()
        {
            stageId = 0;
            int next = 1;
            if (planId > 0)
            {
                try
                {
                    next = Convert.ToInt32(Database.GetValue(
                        "SELECT IFNULL(MAX(stage_number), 0) + 1 FROM treatment_stages WHERE plan_id = @plan",
                        Database.P("@plan", planId)));
                }
                catch (Exception ex)
                {
                    UiHelper.ShowDbError(ex);
                }
            }
            numStageNumber.Value = Math.Min(next, (int)numStageNumber.Maximum);
            txtStageName.Clear();
            dtpStageDate.Value = DateTime.Today;
            cbStageStatus.SelectedItem = StatusPlanned;
            txtStageDescription.Clear();
            groupStages.Text = "2. Етапи вибраного плану";
            dgvStages.ClearSelection();
            ClearItemFields();
            dgvItems.DataSource = null;
            UpdateSections();
        }

        private void btnNewStage_Click(object sender, EventArgs e)
        {
            ClearStageFields();
            UpdateTotals();
            txtStageName.Focus();
        }

        private void btnSaveStage_Click(object sender, EventArgs e)
        {
            if (txtStageName.Text.Trim() == "" || cbStageStatus.SelectedIndex < 0)
            {
                UiHelper.ShowWarning("Вкажіть назву та статус етапу.");
                return;
            }

            MySqlParameter[] parameters =
            {
                Database.P("@plan", planId),
                Database.P("@number", (int)numStageNumber.Value),
                Database.P("@name", txtStageName.Text.Trim()),
                Database.P("@description", UiHelper.NullIfEmpty(txtStageDescription.Text)),
                Database.P("@date", dtpStageDate.Value.Date),
                Database.P("@status", cbStageStatus.SelectedItem.ToString()),
                Database.P("@id", stageId)
            };

            try
            {
                if (stageId == 0)
                {
                    stageId = Database.Insert(
                        "INSERT INTO treatment_stages (plan_id, stage_number, name, description, planned_date, status) " +
                        "VALUES (@plan, @number, @name, @description, @date, @status)", parameters);
                }
                else
                {
                    Database.Execute(
                        "UPDATE treatment_stages SET stage_number = @number, name = @name, description = @description, " +
                        "planned_date = @date, status = @status WHERE id = @id", parameters);
                }
                LoadStages();
                ShowStage(stageId);
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        private void btnDeleteStage_Click(object sender, EventArgs e)
        {
            if (stageId == 0)
            {
                UiHelper.ShowWarning("Виберіть етап у таблиці.");
                return;
            }
            if (!UiHelper.Confirm("Видалити етап \"" + txtStageName.Text + "\" разом з його послугами?"))
                return;

            try
            {
                Database.Execute("DELETE FROM treatment_stages WHERE id = @id", Database.P("@id", stageId));
                ClearStageFields();
                LoadStages();
                LoadPlans();
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        // ======================= ПОЗИЦІЇ (ПОСЛУГИ) =======================

        private void LoadItems()
        {
            try
            {
                dgvItems.DataSource = Database.GetTable(
                    "SELECT id, service_name AS `Послуга`, tooth_numbers AS `Зуби`, quantity AS `Кількість`, " +
                    "unit_price AS `Ціна, грн`, quantity * unit_price AS `Вартість, грн` " +
                    "FROM treatment_items WHERE stage_id = @stage ORDER BY id",
                    Database.P("@stage", stageId));
                UiHelper.HideColumns(dgvItems, "id");
                UiHelper.MoneyColumns(dgvItems, "Ціна, грн", "Вартість, грн");
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
            UpdateTotals();
            UpdateSections();
        }

        private void dgvItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                int id = UiHelper.GetSelectedId(dgvItems);
                DataTable table = Database.GetTable("SELECT * FROM treatment_items WHERE id = @id", Database.P("@id", id));
                if (table.Rows.Count == 0)
                    return;
                DataRow row = table.Rows[0];

                loading = true;   // щоб вибір послуги не перезаписав збережену ціну
                itemId = id;
                cbService.SelectedValue = row["service_id"];
                if (cbService.SelectedIndex < 0)
                    cbService.Text = row["service_name"].ToString();
                txtTeeth.Text = UiHelper.Str(row["tooth_numbers"]);
                numQuantity.Value = Convert.ToDecimal(row["quantity"]);
                numUnitPrice.Value = Convert.ToDecimal(row["unit_price"]);
                groupItems.Text = "3. Послуги вибраного етапу — редагування позиції";
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
            finally
            {
                loading = false;
            }
            UpdateItemTotal();
        }

        private void ClearItemFields()
        {
            loading = true;
            itemId = 0;
            cbService.SelectedIndex = -1;
            txtTeeth.Clear();
            numQuantity.Value = 1;
            numUnitPrice.Value = 0;
            groupItems.Text = "3. Послуги вибраного етапу";
            loading = false;
            UpdateItemTotal();
        }

        // Ціна з прайсу копіюється в позицію плану
        private void cbService_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading || cbService.SelectedIndex < 0)
                return;
            DataRowView service = (DataRowView)cbService.SelectedItem;
            numUnitPrice.Value = Convert.ToDecimal(service["price"]);
        }

        private void ItemValues_ValueChanged(object sender, EventArgs e)
        {
            UpdateItemTotal();
        }

        private void UpdateItemTotal()
        {
            decimal total = numQuantity.Value * numUnitPrice.Value;
            lblItemTotal.Text = "Вартість позиції: " + total.ToString("N2") + " грн";
        }

        // Перевірка номерів зубів: порожньо або список через кому (наприклад, "36, 46")
        private bool ValidateTeeth(string text, out string normalized)
        {
            normalized = "";
            if (text.Trim() == "")
                return true;

            string[] parts = text.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string part in parts)
            {
                int number;
                if (!int.TryParse(part, out number) || !ToothStates.IsValidTooth(number))
                    return false;
                normalized += (normalized == "" ? "" : ", ") + number;
            }
            return true;
        }

        private void btnNewItem_Click(object sender, EventArgs e)
        {
            ClearItemFields();
            dgvItems.ClearSelection();
        }

        private void btnSaveItem_Click(object sender, EventArgs e)
        {
            if (UiHelper.GetId(cbService) == 0)
            {
                UiHelper.ShowWarning("Виберіть послугу.");
                return;
            }
            string teeth;
            if (!ValidateTeeth(txtTeeth.Text, out teeth))
            {
                UiHelper.ShowWarning("Номери зубів вводяться за системою FDI через кому, наприклад: 36, 46.");
                return;
            }

            MySqlParameter[] parameters =
            {
                Database.P("@stage", stageId),
                Database.P("@service", UiHelper.GetId(cbService)),
                Database.P("@serviceName", ((DataRowView)cbService.SelectedItem)["name"].ToString()),
                Database.P("@teeth", UiHelper.NullIfEmpty(teeth)),
                Database.P("@quantity", (int)numQuantity.Value),
                Database.P("@price", numUnitPrice.Value),
                Database.P("@id", itemId)
            };

            try
            {
                if (itemId == 0)
                {
                    Database.Execute(
                        "INSERT INTO treatment_items (stage_id, service_id, service_name, tooth_numbers, quantity, unit_price) " +
                        "VALUES (@stage, @service, @serviceName, @teeth, @quantity, @price)", parameters);
                }
                else
                {
                    Database.Execute(
                        "UPDATE treatment_items SET service_id = @service, service_name = @serviceName, tooth_numbers = @teeth, " +
                        "quantity = @quantity, unit_price = @price WHERE id = @id", parameters);
                }
                ClearItemFields();
                RefreshAfterItemChange();
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        private void btnDeleteItem_Click(object sender, EventArgs e)
        {
            if (itemId == 0)
            {
                UiHelper.ShowWarning("Виберіть позицію в таблиці.");
                return;
            }
            if (!UiHelper.Confirm("Видалити вибрану послугу з етапу?"))
                return;

            try
            {
                Database.Execute("DELETE FROM treatment_items WHERE id = @id", Database.P("@id", itemId));
                ClearItemFields();
                RefreshAfterItemChange();
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        // Після зміни позицій оновлюємо суми в таблицях етапів та планів
        private void RefreshAfterItemChange()
        {
            LoadItems();
            LoadStages();
            LoadPlans();
        }

        // ======================= ПІДСУМКИ =======================

        private void UpdateTotals()
        {
            decimal stageTotal = 0;
            decimal planTotal = 0;
            try
            {
                if (stageId > 0)
                    stageTotal = Convert.ToDecimal(Database.GetValue(
                        "SELECT IFNULL(SUM(quantity * unit_price), 0) FROM treatment_items WHERE stage_id = @stage",
                        Database.P("@stage", stageId)));
                if (planId > 0)
                    planTotal = Convert.ToDecimal(Database.GetValue(
                        "SELECT IFNULL(SUM(i.quantity * i.unit_price), 0) FROM treatment_items i " +
                        "JOIN treatment_stages s ON s.id = i.stage_id WHERE s.plan_id = @plan",
                        Database.P("@plan", planId)));
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
            lblStageTotal.Text = "Вартість етапу: " + stageTotal.ToString("N2") + " грн";
            lblPlanTotal.Text = "Загальна вартість плану: " + planTotal.ToString("N2") + " грн";
        }

        // ======================= ЕКСПОРТ В EXCEL =======================

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (planId == 0)
            {
                UiHelper.ShowWarning("Виберіть план лікування.");
                return;
            }

            try
            {
                DataTable plan = Database.GetTable(
                    "SELECT p.title, u.full_name AS doctor, " +
                    "CONCAT(pt.last_name, ' ', pt.first_name, ' ', IFNULL(pt.middle_name, '')) AS patient, pt.last_name " +
                    "FROM treatment_plans p JOIN users u ON u.id = p.doctor_id JOIN patients pt ON pt.id = p.patient_id " +
                    "WHERE p.id = @plan", Database.P("@plan", planId));
                DataTable stages = Database.GetTable(
                    "SELECT id, stage_number, name, planned_date, status FROM treatment_stages " +
                    "WHERE plan_id = @plan ORDER BY stage_number", Database.P("@plan", planId));
                DataTable items = Database.GetTable(
                    "SELECT i.stage_id, i.service_name, i.tooth_numbers, i.quantity, i.unit_price " +
                    "FROM treatment_items i JOIN treatment_stages s ON s.id = i.stage_id " +
                    "WHERE s.plan_id = @plan ORDER BY i.id", Database.P("@plan", planId));

                if (plan.Rows.Count == 0)
                    return;
                if (stages.Rows.Count == 0)
                {
                    UiHelper.ShowWarning("План не містить жодного етапу.");
                    return;
                }

                DataRow info = plan.Rows[0];
                saveFileDialog.FileName = "Кошторис_" + info["last_name"] + "_" + DateTime.Today.ToString("yyyy-MM-dd") + ".xlsx";
                if (saveFileDialog.ShowDialog() != DialogResult.OK)
                    return;

                decimal total = ExcelExport.ExportEstimate(saveFileDialog.FileName, info["patient"].ToString().Trim(),
                    info["doctor"].ToString(), info["title"].ToString(), stages, items);

                if (UiHelper.Confirm("Кошторис збережено (загальна вартість " + total.ToString("N2") + " грн).\n\n" +
                                     "Відкрити файл зараз?"))
                {
                    Process.Start(saveFileDialog.FileName);
                }
            }
            catch (IOException ex)
            {
                UiHelper.ShowError("Не вдалося записати файл. Можливо, він відкритий в Excel.\n\n" + ex.Message);
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }
    }
}
