using System;
using System.Windows.Forms;

namespace SIMS.Forms
{
    public class CustomerInfoDialog : Form
    {
        private TextBox txtCustomerName = null!;
        private TextBox txtCustomerPhone = null!;
        private TextBox txtCustomerEmail = null!;
        private Button btnOK = null!;
        private Button btnCancel = null!;

        public string CustomerName { get; private set; } = string.Empty;
        public string CustomerPhone { get; private set; } = string.Empty;
        public string CustomerEmail { get; private set; } = string.Empty;

        public CustomerInfoDialog()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form Settings
            this.Text = "Customer Information";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new System.Drawing.Size(400, 250);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = System.Drawing.Color.White;

            // Labels and TextBoxes
            var lblName = new Label
            {
                Text = "Customer Name (Optional):",
                Location = new System.Drawing.Point(20, 20),
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 10)
            };

            txtCustomerName = new TextBox
            {
                Location = new System.Drawing.Point(20, 45),
                Size = new System.Drawing.Size(350, 25),
                Font = new System.Drawing.Font("Segoe UI", 10)
            };

            var lblPhone = new Label
            {
                Text = "Phone (Optional):",
                Location = new System.Drawing.Point(20, 80),
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 10)
            };

            txtCustomerPhone = new TextBox
            {
                Location = new System.Drawing.Point(20, 105),
                Size = new System.Drawing.Size(350, 25),
                Font = new System.Drawing.Font("Segoe UI", 10)
            };

            var lblEmail = new Label
            {
                Text = "Email (Optional):",
                Location = new System.Drawing.Point(20, 140),
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 10)
            };

            txtCustomerEmail = new TextBox
            {
                Location = new System.Drawing.Point(20, 165),
                Size = new System.Drawing.Size(350, 25),
                Font = new System.Drawing.Font("Segoe UI", 10)
            };

            // Buttons
            btnOK = new Button
            {
                Text = "Generate Bill",
                Location = new System.Drawing.Point(215, 205),
                Size = new System.Drawing.Size(100, 35),
                BackColor = System.Drawing.Color.Green,
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold),
                DialogResult = DialogResult.OK
            };
            btnOK.Click += (s, e) => SaveValues();

            btnCancel = new Button
            {
                Text = "Cancel",
                Location = new System.Drawing.Point(325, 205),
                Size = new System.Drawing.Size(45, 35),
                BackColor = System.Drawing.Color.Red,
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold),
                DialogResult = DialogResult.Cancel
            };

            this.Controls.Add(lblName);
            this.Controls.Add(txtCustomerName);
            this.Controls.Add(lblPhone);
            this.Controls.Add(txtCustomerPhone);
            this.Controls.Add(lblEmail);
            this.Controls.Add(txtCustomerEmail);
            this.Controls.Add(btnOK);
            this.Controls.Add(btnCancel);

            this.ResumeLayout(false);
        }

        private void SaveValues()
        {
            CustomerName = txtCustomerName.Text.Trim();
            CustomerPhone = txtCustomerPhone.Text.Trim();
            CustomerEmail = txtCustomerEmail.Text.Trim();
        }
    }
}
