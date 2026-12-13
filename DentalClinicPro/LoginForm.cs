using System;
using System.Data;
using System.Windows.Forms;

namespace DentalClinicPro
{
    /// <summary>
    /// Форма авторизації користувача.
    /// </summary>
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            txtLogin.Focus();
        }

        // Показати або приховати введений пароль
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (login == "" || password == "")
            {
                UiHelper.ShowWarning("Введіть логін і пароль.");
                return;
            }

            try
            {
                DataTable table = Database.GetTable(
                    "SELECT id, password_hash, full_name, role FROM users WHERE login = @login AND is_active = 1",
                    Database.P("@login", login));

                // Перевіряємо пароль за допомогою PBKDF2-хешу
                if (table.Rows.Count == 0 ||
                    !PasswordHelper.VerifyPassword(password, table.Rows[0]["password_hash"].ToString()))
                {
                    UiHelper.ShowWarning("Неправильний логін або пароль.");
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                DataRow user = table.Rows[0];
                Session.UserId = Convert.ToInt32(user["id"]);
                Session.FullName = user["full_name"].ToString();
                Session.Role = user["role"].ToString();

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                UiHelper.ShowDbError(ex);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
