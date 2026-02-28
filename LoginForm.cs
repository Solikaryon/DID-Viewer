using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DIDViewer
{
    public partial class LoginForm : Form
    {
        private readonly (string Server, string Database)[] _servers =
        {
            ("", ""),
            ("", ""),
            ("", ""),
        };

        public string SqlUser { get; private set; } = string.Empty;
        public string SqlPassword { get; private set; } = string.Empty;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            var user = txtUser.Text.Trim();
            var password = txtPassword.Text;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(password))
            {
				MessageBox.Show("Enter username and password.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            btnLogin.Enabled = false;
			lblStatus.Text = "Validating credentials...";

            try
            {
                bool success = false;
                SqlException? lastSqlEx = null;
                Exception? lastOtherEx = null;

                foreach (var (server, database) in _servers)
                {
                    var builder = new SqlConnectionStringBuilder
                    {
                        DataSource = server,
                        InitialCatalog = database,
                        UserID = user,
                        Password = password,
                        IntegratedSecurity = false,
                        Encrypt = true,
                        TrustServerCertificate = true
                    };

                    using var conn = new SqlConnection(builder.ConnectionString);
                    try
                    {
                        conn.Open();
                        success = true;
                        break;
                    }
                    catch (SqlException ex)
                    {
                        lastSqlEx = ex;
                        lastOtherEx = ex;
						// Try the next server; we will handle the summary at the end / Intentamos el siguiente servidor; manejaremos el resumen al final
                    }
                    catch (Exception ex)
                    {
                        lastOtherEx = ex;
                    }
                }

                if (success)
                {
                    SqlUser = user;
                    SqlPassword = password;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    string message;
                    if (lastSqlEx is { Number: 18456 })
                    {
						message = "Incorrect username or password, or no permissions on the configured servers.";
                    }
                    else
                    {
						message = "Credentials could not be validated on the configured servers.\n" +
								  "Check your network or contact IT.";
                    }

					MessageBox.Show(message, "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
					lblStatus.Text = "Login failed.";
                }
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }

        private void BtnCancelar_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
