using System;
using System.Windows.Forms;
/* Program created by Luis Fernando Monjaraz Briseño / Programa creado por Luis Fernando Monjaraz Briseño */
namespace DIDViewer
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            using (var loginForm = new LoginForm())
            {
                var result = loginForm.ShowDialog();
                if (result == DialogResult.OK &&
                    !string.IsNullOrEmpty(loginForm.SqlUser) &&
                    !string.IsNullOrEmpty(loginForm.SqlPassword))
                {
                    Application.Run(new MainForm(loginForm.SqlUser, loginForm.SqlPassword));
                }
            }
        }
    }
}
