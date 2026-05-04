using System;
using System.Windows.Forms;
using FastServePOS.Forms;
using FastServePOS.Helpers;
using FastServePOS.Repositories;
using FastServePOS.Services;

namespace FastServePOS
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            UiPalette.ApplyGlobalStyles();
            ConnectionHelper.InitializeDatabase();

            var authRepository = new AuthRepository();
            var authService = new AuthService(authRepository);

            using (var loginForm = new LoginForm(authService))
            {
                if (loginForm.ShowDialog() == DialogResult.OK && AppSession.Current != null)
                {
                    Application.Run(new MainForm());
                }
            }
        }
    }
}
