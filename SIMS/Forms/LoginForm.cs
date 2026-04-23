using System;
using System.Drawing;
using System.Windows.Forms;
using SIMS.Services;
using SIMS.Helpers;
using SIMS.Services.Interfaces;

namespace SIMS.Forms
{
    public partial class LoginForm : Form
    {
        private IAuthService _authService;
        private TextBox txtUsername = null!;
        private TextBox txtPassword = null!;
        private Button btnLogin = null!;
        private Label lblMessage = null!;
        private Panel panelLogin = null!;

        public LoginForm()
        {
            InitializeComponent();
            _authService = new AuthService();
        }

        private void InitializeComponent()
        {
            this._authService = new SIMS.Services.AuthService();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblMessage = new System.Windows.Forms.Label();
            this.panelLogin = new System.Windows.Forms.Panel();
            
            var lblTitle = new Label() { Text = "STOCKMATE LOGIN", AutoSize = true, Location = new Point(130, 20) };
            UIHelper.StyleLabel(lblTitle, true);
            lblTitle.Location = new Point((350 - lblTitle.Width) / 2, 20); // Center

            var lblUser = new Label() { Text = "Username", Location = new System.Drawing.Point(50, 70), AutoSize = true };
            UIHelper.StyleLabel(lblUser);
            
            var lblPass = new Label() { Text = "Password", Location = new System.Drawing.Point(50, 140), AutoSize = true };
            UIHelper.StyleLabel(lblPass);

            this.SuspendLayout();
            
            // Frame styling
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = UIHelper.BackgroundColor;
            
            // txtUsername
            this.txtUsername.Location = new System.Drawing.Point(50, 95);
            this.txtUsername.Size = new System.Drawing.Size(250, 30);
            UIHelper.StyleTextBox(txtUsername);

            // txtPassword
            this.txtPassword.Location = new System.Drawing.Point(50, 165);
            this.txtPassword.Size = new System.Drawing.Size(250, 30);
            this.txtPassword.PasswordChar = '*';
            UIHelper.StyleTextBox(txtPassword);

            // btnLogin
            this.btnLogin.Location = new System.Drawing.Point(50, 220);
            this.btnLogin.Size = new System.Drawing.Size(250, 40);
            this.btnLogin.Text = "LOGIN";
            UIHelper.StyleButton(btnLogin);
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            // lblMessage
            this.lblMessage.Location = new System.Drawing.Point(50, 270);
            this.lblMessage.Size = new System.Drawing.Size(250, 23);
            this.lblMessage.ForeColor = Color.Red;
            this.lblMessage.TextAlign = ContentAlignment.MiddleCenter;

            // LoginForm
            this.ClientSize = new System.Drawing.Size(400, 350);
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUser);
            this.Controls.Add(lblPass);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.lblMessage);
            
            // Re-center all controls for the new width
            lblTitle.Location = new Point((400 - lblTitle.Width) / 2, 20);
            txtUsername.Location = new Point((400 - txtUsername.Width) / 2, 95);
            txtPassword.Location = new Point((400 - txtPassword.Width) / 2, 165);
            btnLogin.Location = new Point((400 - btnLogin.Width) / 2, 220);
            lblMessage.Location = new Point((400 - lblMessage.Width) / 2, 270);
            
            // Adjust labels to align with textboxes
            lblUser.Location = new Point(txtUsername.Left, 70);
            lblPass.Location = new Point(txtPassword.Left, 140);
            
            this.Text = "StockMate - Secure Login";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            var user = _authService.Login(username, password);
            if (user != null)
            {
                this.Hide();
                if (user.Role == "Admin")
                {
                    new AdminDashboard(user).ShowDialog();
                }
                else
                {
                    new ShopkeeperDashboard(user).ShowDialog();
                }
                this.Close();
            }
            else
            {
                lblMessage.Text = "Invalid username or password.";
            }
        }
    }
}
