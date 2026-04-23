using System;
using System.Drawing;
using System.Windows.Forms;
using SIMS.Services;
using SIMS.Models;
using SIMS.Helpers;

using SIMS.Services.Interfaces;

namespace SIMS.Forms
{
    public class ShopkeeperForm : Form
    {
        private IAuthService _authService;
        private TextBox txtUsername = null!, txtPassword = null!;
        private Button btnSave = null!;
        private Button btnCancel = null!;

        public ShopkeeperForm()
        {
            _authService = new AuthService();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.txtUsername = new TextBox();
            this.txtPassword = new TextBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();

            this.SuspendLayout();

            // Form Defaults
            this.Text = "Add Shopkeeper";
            this.ClientSize = new System.Drawing.Size(400, 250);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = UIHelper.BackgroundColor;

            int labelX = 30;
            int inputX = 120;
            int startY = 30;
            int gap = 50;

            // Labels & Inputs
            AddControl("Username:", txtUsername, labelX, inputX, startY);
            AddControl("Password:", txtPassword, labelX, inputX, startY + gap);
            txtPassword.PasswordChar = '*';

            // Buttons
            this.btnSave.Text = "SAVE";
            this.btnSave.Location = new System.Drawing.Point(inputX, startY + gap * 2 + 10);
            this.btnSave.Size = new System.Drawing.Size(100, 40);
            UIHelper.StyleButton(btnSave, true);
            this.btnSave.Click += BtnSave_Click;

            this.btnCancel.Text = "CANCEL";
            this.btnCancel.Location = new System.Drawing.Point(inputX + 110, startY + gap * 2 + 10);
            this.btnCancel.Size = new System.Drawing.Size(100, 40);
            UIHelper.StyleButton(btnCancel, false);
            this.btnCancel.Click += (s, e) => this.Close();

            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void AddControl(string labelText, TextBox textBox, int lblX, int txtX, int y)
        {
            var lbl = new Label { Text = labelText, Location = new Point(lblX, y + 5), AutoSize = true };
            UIHelper.StyleLabel(lbl);
            
            textBox.Location = new Point(txtX, y);
            textBox.Size = new Size(220, 30);
            UIHelper.StyleTextBox(textBox);
            
            this.Controls.Add(lbl);
            this.Controls.Add(textBox);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(txtUsername.Text)) throw new Exception("Username is required.");
                if (string.IsNullOrWhiteSpace(txtPassword.Text)) throw new Exception("Password is required.");
                
                _authService.RegisterUser(txtUsername.Text.Trim(), txtPassword.Text.Trim(), "Shopkeeper");
                MessageBox.Show("Shopkeeper Added Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
