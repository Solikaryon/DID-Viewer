using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DIDViewer
{
    public partial class MainForm : Form
    {
        private sealed class DbConfig
        {
            public string Server { get; }
            public string Database { get; }
            public string UserId { get; }
            public string Password { get; }

            public DbConfig(string server, string database, string userId, string password)
            {
                Server = server;
                Database = database;
                UserId = userId;
                Password = password;
            }
        }

        private readonly DbConfig[] _bases =
        {
			// B1 and B2: the t_did table is in fujidb / B1 y B2: la tabla t_did está en fujidb
            new DbConfig("", "", "", ""),
			// Adjust these two if they also use fujidb or another DB / Ajusta estas dos si también usan fujidb u otra BD
            new DbConfig("", "", "", ""),   // B5 y B7
            new DbConfig("", "", "", ""),   // B8
        };

        private DbConfig? _currentDb;
        private int _selectedServerIndex = -1;

        private string _loginUser;
        private string _loginPassword;

        private readonly System.Windows.Forms.Timer _searchTimer;
        private int _searchDotState;

        private readonly List<(string Code, string Label)> _didptypChoices = new()
        {
            ("0", "Tray"),
            ("1", "Bulk"),
            ("2", "Adhesive"),
            ("3", "Emboss"),
            ("4", "Paper"),
            ("5", "Stick"),
            ("6", "Flipchip"),
            ("7", "STU"),
            ("8", "Paper/Emboss"),
        };

        public MainForm(string loginUser, string loginPassword)
        {
            _loginUser = loginUser;
            _loginPassword = loginPassword;

            InitializeComponent();

            foreach (var (code, label) in _didptypChoices)
            {
                cmbDidptyp.Items.Add($"{code}: {label}");
            }

            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = true;
            grid.ReadOnly = true;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            grid.CellFormatting += Grid_CellFormatting;
            grid.SelectionChanged += Grid_SelectionChanged;

            _searchTimer = new System.Windows.Forms.Timer();
            _searchTimer.Interval = 400;
            _searchTimer.Tick += SearchTimer_Tick;
        }

        private void SetCurrentDb(int index, string logicalName)
        {
            if (index < 0 || index >= _bases.Length)
            {
				ShowMessage("Invalid database index.");
                return;
            }

            _currentDb = _bases[index];
            _selectedServerIndex = index;
            UpdateServerButtonStyles();

            // Clear table and selection when changing server / Limpiar tabla y selección al cambiar de servidor
            grid.DataSource = null;
            cmbDidptyp.SelectedIndex = -1;
            txtDidtray.Text = string.Empty;

            const string errorMessage =
                "The connection could not be established,\n" +
                "please check your credentials/connection or change the server (in most cases this is solved " +
                "by changing to a network that is allowed by IT to access that database).\n" +
                "Remember that you can only access the server if you have a NEXIM account on that server.";

            try
            {
                using var conn = CreateConnection();
                conn.Open();

				ShowMessage($"Connection successful: {logicalName} ({_currentDb.Server})");
				MessageBox.Show("Connection successful.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                ShowMessage(errorMessage);
				MessageBox.Show(errorMessage, "Connection error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateServerButtonStyles()
        {
            var green = System.Drawing.Color.FromArgb(0x5F, 0xC6, 0x5F);  // #5FC65F
            var white = System.Drawing.Color.White;

            void SetButtonStyle(System.Windows.Forms.Button btn, int idx)
            {
                bool isSelected = idx == _selectedServerIndex;
                btn.FlatAppearance.BorderColor = isSelected ? green : white;
                btn.FlatAppearance.BorderSize = isSelected ? 2 : 1;
            }

            SetButtonStyle(btnB1B2, 0);
            SetButtonStyle(btnB5B7, 1);
            SetButtonStyle(btnB8, 2);
        }

        private SqlConnection CreateConnection()
        {
            if (_currentDb == null)
            {
				throw new InvalidOperationException("Select a server first (B1/B2, B5/B7 or B8).");
            }

            var builder = new SqlConnectionStringBuilder
            {
                DataSource = _currentDb.Server,
                InitialCatalog = _currentDb.Database,
                UserID = _loginUser,
                Password = _loginPassword,
                IntegratedSecurity = false,
                Encrypt = true,
                TrustServerCertificate = true
            };

            return new SqlConnection(builder.ConnectionString);
        }

        private void ShowMessage(string message)
        {
            txtLog.Text = message;
        }

        private void BtnB1B2_Click(object? sender, EventArgs e) => SetCurrentDb(0, "B1 y B2");

        private void BtnB5B7_Click(object? sender, EventArgs e) => SetCurrentDb(1, "B5 y B7");

        private void BtnB8_Click(object? sender, EventArgs e) => SetCurrentDb(2, "B8");

        private void BtnCambioUsuario_Click(object? sender, EventArgs e)
        {
            using var loginForm = new LoginForm();
            var result = loginForm.ShowDialog(this);
            if (result == DialogResult.OK &&
                !string.IsNullOrEmpty(loginForm.SqlUser) &&
                !string.IsNullOrEmpty(loginForm.SqlPassword))
            {
				// Update credentials in memory for future connections / Actualizar credenciales en memoria para futuras conexiones
				// (they are not saved to disk nor logged) / (no se guardan en disco ni se loguean)
                _loginUser = loginForm.SqlUser;
                _loginPassword = loginForm.SqlPassword;

				ShowMessage("NEXIM user updated successfully.");

				// Clear results to avoid using data from the previous session / Limpiar resultados para evitar usar datos de la sesión anterior
                grid.DataSource = null;
                cmbDidptyp.SelectedIndex = -1;
                txtDidtray.Text = string.Empty;
            }
        }

        private void TxtDiddid_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                _ = BuscarAsync();
            }
        }

        private void TxtDidbarno_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                _ = BuscarAsync();
            }
        }

        private void BtnBuscar_Click(object? sender, EventArgs e) => _ = BuscarAsync();

        private void StartSearchAnimation()
        {
            _searchDotState = 0;
            _searchTimer.Start();
        }

        private void StopSearchAnimation()
        {
            _searchTimer.Stop();
        }

        private void SearchTimer_Tick(object? sender, EventArgs e)
        {
			string baseText = "Searching";
            string suffix = _searchDotState switch
            {
                0 => string.Empty,
                1 => ".",
                2 => "..",
                3 => "...",
                _ => string.Empty
            };

            txtLog.Text = baseText + suffix;
            _searchDotState = (_searchDotState + 1) % 4;
        }

        private async Task BuscarAsync()
        {
            if (_currentDb == null)
            {
				MessageBox.Show("Select a server first (B1 and B2, B5 and B7 or B8).", "Information",
					MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var diddid = txtDiddid.Text.Trim();
            var didbarno = txtDidbarno.Text.Trim();

            if (string.IsNullOrEmpty(diddid) && string.IsNullOrEmpty(didbarno))
            {
				MessageBox.Show("Enter DIDDID or DIDBARNO to search.", "Information",
					MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                StartSearchAnimation();

                var table = new DataTable();

                await Task.Run(() =>
                {
                    using var conn = CreateConnection();
                    conn.Open();

                    using var cmd = conn.CreateCommand();

                    const string selectColumns =
                        "SELECT DIDDID, DIDBARNO, DIDQTY, DIDMCMDF, DIDFMDF, DIDMDF, " +
                        "DIDNOTE1, DIDNOTE2, DIDNOTE3, DIDNOTE4, DIDPTYP, DIDTRAYPACKAGE ";

                    if (!string.IsNullOrEmpty(diddid) && string.IsNullOrEmpty(didbarno))
                    {
                        cmd.CommandText = selectColumns + "FROM t_did WHERE DIDDID = @diddid";
                        cmd.Parameters.Add(new SqlParameter("@diddid", SqlDbType.VarChar, 100) { Value = diddid });
                    }
                    else if (string.IsNullOrEmpty(diddid) && !string.IsNullOrEmpty(didbarno))
                    {
                        cmd.CommandText = selectColumns + "FROM t_did WHERE DIDBARNO = @didbarno";
                        cmd.Parameters.Add(new SqlParameter("@didbarno", SqlDbType.VarChar, 100) { Value = didbarno });
                    }
                    else
                    {
                        cmd.CommandText =
                            selectColumns +
                            "FROM t_did WHERE DIDDID = @diddid OR DIDBARNO = @didbarno";
                        cmd.Parameters.Add(new SqlParameter("@diddid", SqlDbType.VarChar, 100) { Value = diddid });
                        cmd.Parameters.Add(new SqlParameter("@didbarno", SqlDbType.VarChar, 100) { Value = didbarno });
                    }

                    using var adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(table);
                });

                grid.DataSource = table;

                if (table.Rows.Count == 0)
                {
					ShowMessage("No results.");
                }
                else
                {
					ShowMessage($"Records found: {table.Rows.Count}");
                }
            }
            catch (Exception ex)
            {
				MessageBox.Show($"Query error:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				ShowMessage("Query error, check the error message.");
            }
            finally
            {
                StopSearchAnimation();
            }
        }

        private void Grid_SelectionChanged(object? sender, EventArgs e)
        {
            if (grid.CurrentRow == null || grid.CurrentRow.DataBoundItem is not DataRowView view)
                return;

            var row = view.Row;

            string didptyp = row.Table.Columns.Contains("DIDPTYP") && row["DIDPTYP"] != DBNull.Value
                ? Convert.ToString(row["DIDPTYP"]) ?? string.Empty
                : string.Empty;

            string didtray = row.Table.Columns.Contains("DIDTRAYPACKAGE") && row["DIDTRAYPACKAGE"] != DBNull.Value
                ? Convert.ToString(row["DIDTRAYPACKAGE"]) ?? string.Empty
                : string.Empty;

            int idx = -1;
            for (int i = 0; i < _didptypChoices.Count; i++)
            {
                if (_didptypChoices[i].Code == didptyp)
                {
                    idx = i;
                    break;
                }
            }
            cmbDidptyp.SelectedIndex = idx;
            txtDidtray.Text = didtray;
        }

        private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (grid.DataSource is not DataTable table)
                return;

            string columnName = table.Columns[e.ColumnIndex].ColumnName;
            if (!columnName.Equals("DIDPTYP", StringComparison.OrdinalIgnoreCase) &&
                !columnName.Equals("DIDTRAYPACKAGE", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            // Get the values of DIDPTYP and DIDTRAYPACKAGE from the current row / Obtenemos los valores de DIDPTYP y DIDTRAYPACKAGE de la fila actual
            if (e.RowIndex < 0 || e.RowIndex >= table.Rows.Count)
                return;

            var row = table.Rows[e.RowIndex];

            string didptyp = row.Table.Columns.Contains("DIDPTYP") && row["DIDPTYP"] != DBNull.Value
                ? Convert.ToString(row["DIDPTYP"]) ?? string.Empty
                : string.Empty;

            string didtray = row.Table.Columns.Contains("DIDTRAYPACKAGE") && row["DIDTRAYPACKAGE"] != DBNull.Value
                ? Convert.ToString(row["DIDTRAYPACKAGE"]) ?? string.Empty
                : string.Empty;

            bool isValidPair =
                (didptyp == "0" && didtray == "1") ||           // DIDPTYP = 0  => DIDTRAYPACKAGE = 1
                (int.TryParse(didptyp, out var n) && n > 1 && didtray == "0"); // DIDPTYP > 1 => DIDTRAYPACKAGE = 0

            var green = System.Drawing.Color.FromArgb(0x5F, 0xC6, 0x5F);  // #5FC65F
            var red = System.Drawing.Color.FromArgb(0xFE, 0x54, 0x54);    // #FE5454

            e.CellStyle.BackColor = isValidPair ? green : red;
            e.CellStyle.ForeColor = System.Drawing.Color.Black;
        }

        private void CmbDidptyp_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbDidptyp.SelectedItem is not string sel || string.IsNullOrWhiteSpace(sel))
                return;

            var code = sel.Split(':')[0].Trim();

            // Rule: if DIDPTYP = 0 -> DIDTRAYPACKAGE = 1; otherwise -> 0 / Regla: si DIDPTYP = 0 -> DIDTRAYPACKAGE = 1; en cualquier otro caso -> 0
            txtDidtray.Text = code == "0" ? "1" : "0";
        }

        private async void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (_currentDb == null)
            {
				MessageBox.Show("Select a server first.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (grid.SelectedRows.Count == 0)
            {
				MessageBox.Show("Select at least one row to update.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (cmbDidptyp.SelectedItem is not string sel || string.IsNullOrWhiteSpace(sel))
            {
				MessageBox.Show("Select a value for DIDPTYP.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string didptypCode = sel.Split(':')[0].Trim();
            string didtrayVal = txtDidtray.Text.Trim();

            try
            {
                // Commented: SQL to create history table that modifies database integrity
                // Replace with appropriate SQL:
                // const string ensureHistoryTableSql = @"
                // IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'T_DIDHistoryChanges' AND schema_id = SCHEMA_ID('dbo'))
                // BEGIN
                //     CREATE TABLE dbo.T_DIDHistoryChanges
                //     (
                //         Id INT IDENTITY(1,1) PRIMARY KEY,
                //         UserName NVARCHAR(128) NOT NULL,
                //         DIDDID VARCHAR(100) NOT NULL,
                //         DIDBARNO VARCHAR(100) NULL,
                //         ChangeDateTime DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
                //         ChangeDescription NVARCHAR(4000) NOT NULL
                //     );
                // END";

			// Commented: Admin connection to create history table and log changes
                // Replace with appropriate admin connection using valid credentials:
                // using var adminConn = new SqlConnection(new SqlConnectionStringBuilder
                // {
                //     DataSource = _currentDb.Server,
                //     InitialCatalog = _currentDb.Database,
                //     UserID = "[admin_user_here]",
                //     Password = "[admin_password_here]",
                //     IntegratedSecurity = false,
                //     Encrypt = true,
                //     TrustServerCertificate = true
                // }.ConnectionString);
                //
                // adminConn.Open();
                // using (var ensureCmd = adminConn.CreateCommand())
                // {
                //     ensureCmd.CommandText = ensureHistoryTableSql;
                //     ensureCmd.ExecuteNonQuery();
                // }

                SqlConnection adminConn = null; // Placeholder for admin connection if needed for history logging / Marcador de posición para conexión admin si se necesita para logueo de historial
                using var conn = CreateConnection();
                conn.Open();

                int totalAffected = 0;

                foreach (DataGridViewRow dgvRow in grid.SelectedRows)
                {
                    if (dgvRow.DataBoundItem is not DataRowView view)
                        continue;

                    var row = view.Row;
                    if (!row.Table.Columns.Contains("DIDDID") || row["DIDDID"] == DBNull.Value)
                        continue;

                    var diddid = Convert.ToString(row["DIDDID"]);
                    if (string.IsNullOrWhiteSpace(diddid))
                        continue;

                    string? originalDidptyp = row.Table.Columns.Contains("DIDPTYP") && row["DIDPTYP"] != DBNull.Value
                        ? Convert.ToString(row["DIDPTYP"])
                        : null;

                    string? originalDidtray = row.Table.Columns.Contains("DIDTRAYPACKAGE") && row["DIDTRAYPACKAGE"] != DBNull.Value
                        ? Convert.ToString(row["DIDTRAYPACKAGE"])
                        : null;

                    string? didbarno = row.Table.Columns.Contains("DIDBARNO") && row["DIDBARNO"] != DBNull.Value
                        ? Convert.ToString(row["DIDBARNO"])
                        : null;

                    // Commented: UPDATE query that modifies database integrity
                    // This query updates DIDPTYP and DIDTRAYPACKAGE fields in t_did table
                    // Replace with: UPDATE dbo.t_did SET DIDPTYP = @didptyp, DIDTRAYPACKAGE = @didtray WHERE DIDDID = @diddid
                    // using (var cmd = conn.CreateCommand())
                    // {
                    //     cmd.CommandText = "UPDATE dbo.t_did SET DIDPTYP = @didptyp, DIDTRAYPACKAGE = @didtray WHERE DIDDID = @diddid";
                    //     cmd.Parameters.AddWithValue("@didptyp", didptypCode);
                    //     cmd.Parameters.AddWithValue("@didtray", didtrayVal);
                    //     cmd.Parameters.AddWithValue("@diddid", diddid);
                    //     totalAffected += cmd.ExecuteNonQuery();
                    // }

                    // totalAffected += 0; // Query execution disabled

					// Register change history / Registrar historial de cambios
                    var cambios = new System.Collections.Generic.List<string>();
                    if (originalDidptyp != didptypCode)
                    {
                        cambios.Add($"DIDPTYP {originalDidptyp ?? "(null)"}->{didptypCode}");
                    }
                    if (originalDidtray != didtrayVal)
                    {
                        cambios.Add($"DIDTRAYPACKAGE {originalDidtray ?? "(null)"}->{didtrayVal}");
                    }

                    string changeDescription = cambios.Count > 0
                        ? string.Join("; ", cambios)
                        : "No changes in DIDPTYP/DIDTRAYPACKAGE";

                    // Commented: INSERT query to history table that modifies database integrity
                    // This query logs changes to T_DIDHistoryChanges table
                    // To enable: Uncomment the admin connection first, then use:
                    // if (adminConn != null)
                    // {
                    //     using var historyCmd = adminConn.CreateCommand();
                    //     historyCmd.CommandText =
                    //         "INSERT INTO dbo.T_DIDHistoryChanges (UserName, DIDDID, DIDBARNO, ChangeDescription) " +
                    //         "VALUES (@user, @diddid, @didbarno, @desc)";
                    //     historyCmd.Parameters.AddWithValue("@user", _loginUser);
                    //     historyCmd.Parameters.AddWithValue("@diddid", diddid);
                    //     historyCmd.Parameters.AddWithValue("@didbarno", (object?)didbarno ?? DBNull.Value);
                    //     historyCmd.Parameters.AddWithValue("@desc", changeDescription);
                    //     historyCmd.ExecuteNonQuery();
                    // }
                }

				ShowMessage($"Records updated: {totalAffected}");

                if (totalAffected > 0)
                {
					MessageBox.Show("Information updated successfully.", "Confirmation",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
					MessageBox.Show("No records were updated.", "Information",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // Refrescar datos de la búsqueda actual
                await BuscarAsync();
            }
            catch (Exception ex)
            {
				MessageBox.Show($"Could not update:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				ShowMessage("Error updating records.");
            }
        }
    }
}
