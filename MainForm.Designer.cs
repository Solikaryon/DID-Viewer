using System.Drawing;

namespace DIDViewer
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null!;
        private System.Windows.Forms.Button btnB1B2;
        private System.Windows.Forms.Button btnB5B7;
        private System.Windows.Forms.Button btnB8;
        private System.Windows.Forms.Button btnCambioUsuario;
        private System.Windows.Forms.Label lblDiddid;
        private System.Windows.Forms.TextBox txtDiddid;
        private System.Windows.Forms.Label lblDidbarno;
        private System.Windows.Forms.TextBox txtDidbarno;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.Label lblDidptyp;
        private System.Windows.Forms.ComboBox cmbDidptyp;
        private System.Windows.Forms.Label lblDidtray;
        private System.Windows.Forms.TextBox txtDidtray;
        private System.Windows.Forms.Button btnGuardar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnB1B2 = new System.Windows.Forms.Button();
            this.btnB5B7 = new System.Windows.Forms.Button();
            this.btnB8 = new System.Windows.Forms.Button();
            this.btnCambioUsuario = new System.Windows.Forms.Button();
            this.lblDiddid = new System.Windows.Forms.Label();
            this.txtDiddid = new System.Windows.Forms.TextBox();
            this.lblDidbarno = new System.Windows.Forms.Label();
            this.txtDidbarno = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.grid = new System.Windows.Forms.DataGridView();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.rightPanel = new System.Windows.Forms.Panel();
            this.lblDidptyp = new System.Windows.Forms.Label();
            this.cmbDidptyp = new System.Windows.Forms.ComboBox();
            this.lblDidtray = new System.Windows.Forms.Label();
            this.txtDidtray = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.rightPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(0x0b, 0x2f, 0x5a);
            this.ClientSize = new System.Drawing.Size(980, 400);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Jabil - DID Viewer";
            // 
            // btnB1B2
            // 
            this.btnB1B2.Location = new Point(20, 20);
            this.btnB1B2.Size = new Size(100, 30);
            this.btnB1B2.Text = "B1 and B2";
            this.btnB1B2.ForeColor = Color.White;
            this.btnB1B2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnB1B2.FlatAppearance.BorderSize = 1;
            this.btnB1B2.FlatAppearance.BorderColor = Color.White;
            this.btnB1B2.Click += BtnB1B2_Click;
            // 
            // btnB5B7
            // 
            this.btnB5B7.Location = new Point(20, 60);
            this.btnB5B7.Size = new Size(100, 30);
            this.btnB5B7.Text = "B5 and B7";
            this.btnB5B7.ForeColor = Color.White;
            this.btnB5B7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnB5B7.FlatAppearance.BorderSize = 1;
            this.btnB5B7.FlatAppearance.BorderColor = Color.White;
            this.btnB5B7.Click += BtnB5B7_Click;
            // 
            // btnB8
            // 
            this.btnB8.Location = new Point(20, 100);
            this.btnB8.Size = new Size(100, 30);
            this.btnB8.Text = "B8";
            this.btnB8.ForeColor = Color.White;
            this.btnB8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnB8.FlatAppearance.BorderSize = 1;
            this.btnB8.FlatAppearance.BorderColor = Color.White;
            this.btnB8.Click += BtnB8_Click;
            // 
            // btnCambioUsuario
            // 
            // btnCambioUsuario
            this.btnCambioUsuario.Location = new Point(20, 150);
            this.btnCambioUsuario.Size = new Size(100, 32);
            this.btnCambioUsuario.Font = new Font("Segoe UI", 7F, FontStyle.Regular, GraphicsUnit.Point);
            this.btnCambioUsuario.Text = "Change User";
            this.btnCambioUsuario.ForeColor = Color.White;
            this.btnCambioUsuario.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCambioUsuario.FlatAppearance.BorderSize = 1;
            this.btnCambioUsuario.FlatAppearance.BorderColor = Color.White;
            this.btnCambioUsuario.Click += BtnCambioUsuario_Click;
            // 
            // lblDiddid
            // 
            this.lblDiddid.AutoSize = true;
            this.lblDiddid.ForeColor = Color.White;
            this.lblDiddid.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.lblDiddid.Location = new Point(140, 25);
            this.lblDiddid.Text = "DIDDID:";
            // 
            // txtDiddid
            // 
            this.txtDiddid.Location = new Point(200, 22);
            this.txtDiddid.Width = 180;
            this.txtDiddid.KeyDown += TxtDiddid_KeyDown;
            // 
            // lblDidbarno
            // 
            this.lblDidbarno.AutoSize = true;
            this.lblDidbarno.ForeColor = Color.White;
            this.lblDidbarno.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.lblDidbarno.Location = new Point(400, 25);
            this.lblDidbarno.Text = "DIDBARNO:";
            // 
            // txtDidbarno
            // 
            this.txtDidbarno.Location = new Point(480, 22);
            this.txtDidbarno.Width = 180;
            this.txtDidbarno.KeyDown += TxtDidbarno_KeyDown;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Text = "Search";
            this.btnBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.btnBuscar.Location = new Point(680, 20);
            this.btnBuscar.Size = new Size(90, 28);
            this.btnBuscar.ForeColor = Color.White;
            this.btnBuscar.Click += BtnBuscar_Click;
            // 
            // grid
            // 
            this.grid.Location = new Point(140, 70);
            this.grid.Size = new Size(620, 240);
            this.grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.grid.BackgroundColor = Color.White;
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            // 
            // txtLog
            // 
            this.txtLog.Location = new Point(140, 320);
            this.txtLog.Size = new Size(620, 50);
            this.txtLog.Multiline = true;
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            // 
            // rightPanel
            // 
            this.rightPanel.Location = new Point(780, 70);
            this.rightPanel.Size = new Size(180, 160);
            this.rightPanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.rightPanel.BackColor = Color.FromArgb(0x0b, 0x2f, 0x5a);
            // 
            // lblDidptyp
            // 
            this.lblDidptyp.AutoSize = true;
            this.lblDidptyp.ForeColor = Color.White;
            this.lblDidptyp.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblDidptyp.Location = new Point(10, 10);
            this.lblDidptyp.Text = "DIDPTYP:";
            // 
            // cmbDidptyp
            // 
            this.cmbDidptyp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDidptyp.Location = new Point(10, 30);
            this.cmbDidptyp.Width = 150;
            this.cmbDidptyp.SelectedIndexChanged += CmbDidptyp_SelectedIndexChanged;
            // 
            // lblDidtray
            // 
            this.lblDidtray.AutoSize = true;
            this.lblDidtray.ForeColor = Color.White;
            this.lblDidtray.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.lblDidtray.Location = new Point(10, 70);
            this.lblDidtray.Text = "DIDTRAYPACKAGE:";
            // 
            // txtDidtray
            // 
            this.txtDidtray.Location = new Point(10, 90);
            this.txtDidtray.Width = 80;
            this.txtDidtray.ReadOnly = true;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Text = "Save";
            this.btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            this.btnGuardar.Location = new Point(10, 120);
            this.btnGuardar.Size = new Size(80, 28);
            this.btnGuardar.ForeColor = Color.White;
            this.btnGuardar.Click += BtnGuardar_Click;

            this.rightPanel.Controls.Add(this.lblDidptyp);
            this.rightPanel.Controls.Add(this.cmbDidptyp);
            this.rightPanel.Controls.Add(this.lblDidtray);
            this.rightPanel.Controls.Add(this.txtDidtray);
            this.rightPanel.Controls.Add(this.btnGuardar);

            this.Controls.Add(this.btnB1B2);
            this.Controls.Add(this.btnB5B7);
            this.Controls.Add(this.btnB8);
            this.Controls.Add(this.btnCambioUsuario);
            this.Controls.Add(this.lblDiddid);
            this.Controls.Add(this.txtDiddid);
            this.Controls.Add(this.lblDidbarno);
            this.Controls.Add(this.txtDidbarno);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.rightPanel);

            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.rightPanel.ResumeLayout(false);
            this.rightPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
