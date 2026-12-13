using System;
using System.Windows.Forms;

namespace DentalClinicPro
{
    internal static class Program
    {
        /// <summary>
        /// Точка входу в програму.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Цикл дозволяє змінити користувача без перезапуску програми
            while (true)
            {
                using (LoginForm loginForm = new LoginForm())
                {
                    if (loginForm.ShowDialog() != DialogResult.OK)
                        return;
                }

                MainForm mainForm = new MainForm();
                Application.Run(mainForm);

                if (!mainForm.LogoutRequested)
                    return;

                Session.Clear();
            }
        }
    }
}
