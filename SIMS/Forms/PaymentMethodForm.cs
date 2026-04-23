using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SIMS.Models;
using SIMS.Helpers;

namespace SIMS.Forms
{
    public class PaymentMethodForm : Form
    {
        private Panel headerPanel = null!;
        private Panel methodPanel = null!;
        private Panel detailsPanel = null!;
        private Button btnPayPal = null!;
        private Button btnCreditCard = null!;
        private Button btnCash = null!;
        private GroupBox groupPaymentDetails = null!;
        private Label lblCardNumber = null!;
        private TextBox txtCardNumber = null!;
        private Label lblCardName = null!;
        private TextBox txtCardName = null!;
        private Label lblExpiry = null!;
        private TextBox txtExpiry = null!;
        private Label lblCVV = null!;
        private TextBox txtCVV = null!;
        private Label lblEmail = null!;
        private TextBox txtEmail = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
        private Button btnConfirmPayment = null!;
        private Button btnCancel = null!;
        private Label lblStatus = null!;
        private decimal _totalAmount;
        private string _selectedMethod = "";

        public string SelectedMethod => _selectedMethod;
        public PaymentInfo? PaymentDetails { get; private set; }

        public PaymentMethodForm(decimal amount)
        {
            _totalAmount = amount;
            InitializeComponent();
            LoadPaymentMethods();
        }

        private void InitializeComponent()
        {
            this.Text = "Select Payment Method - StockMate";
            this.Size = new System.Drawing.Size(700, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10);

            // Header Panel
            headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 100;
            headerPanel.BackColor = Color.FromArgb(41, 128, 185); // Nice blue
            headerPanel.Padding = new Padding(20);

            Label lblTitle = new Label();
            lblTitle.Text = "Select Payment Method";
            lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 15);
            headerPanel.Controls.Add(lblTitle);

            Label lblAmount = new Label();
            lblAmount.Text = $"Amount to Pay: Rs.{_totalAmount:N2}";
            lblAmount.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblAmount.ForeColor = Color.White;
            lblAmount.AutoSize = true;
            lblAmount.Location = new Point(20, 50);
            headerPanel.Controls.Add(lblAmount);

            // Method Selection Panel
            methodPanel = new Panel();
            methodPanel.Dock = DockStyle.Top;
            methodPanel.Height = 180;
            methodPanel.BackColor = Color.White;
            methodPanel.Padding = new Padding(30, 30, 30, 0);

            Label lblChooseMethod = new Label();
            lblChooseMethod.Text = "Choose Payment Method:";
            lblChooseMethod.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblChooseMethod.Location = new Point(30, 10);
            lblChooseMethod.AutoSize = true;
            methodPanel.Controls.Add(lblChooseMethod);

            // PayPal Button
            btnPayPal = new Button();
            btnPayPal.Text = "🔵 PayPal";
            btnPayPal.Size = new Size(180, 80);
            btnPayPal.Location = new Point(30, 50);
            btnPayPal.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnPayPal.FlatStyle = FlatStyle.Flat;
            btnPayPal.FlatAppearance.BorderSize = 2;
            btnPayPal.FlatAppearance.BorderColor = Color.LightGray;
            btnPayPal.BackColor = Color.White;
            btnPayPal.ForeColor = Color.FromArgb(0, 84, 153); // PayPal blue
            btnPayPal.Cursor = Cursors.Hand;
            btnPayPal.Click += (s, e) => SelectPayPal();
            methodPanel.Controls.Add(btnPayPal);

            // Credit Card Button
            btnCreditCard = new Button();
            btnCreditCard.Text = "💳 Credit Card";
            btnCreditCard.Size = new Size(180, 80);
            btnCreditCard.Location = new Point(230, 50);
            btnCreditCard.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnCreditCard.FlatStyle = FlatStyle.Flat;
            btnCreditCard.FlatAppearance.BorderSize = 2;
            btnCreditCard.FlatAppearance.BorderColor = Color.LightGray;
            btnCreditCard.BackColor = Color.White;
            btnCreditCard.ForeColor = Color.FromArgb(52, 152, 219); // Card blue
            btnCreditCard.Cursor = Cursors.Hand;
            btnCreditCard.Click += (s, e) => SelectCreditCard();
            methodPanel.Controls.Add(btnCreditCard);

            // Cash Button
            btnCash = new Button();
            btnCash.Text = "💵 Cash";
            btnCash.Size = new Size(180, 80);
            btnCash.Location = new Point(430, 50);
            btnCash.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnCash.FlatStyle = FlatStyle.Flat;
            btnCash.FlatAppearance.BorderSize = 2;
            btnCash.FlatAppearance.BorderColor = Color.LightGray;
            btnCash.BackColor = Color.White;
            btnCash.ForeColor = Color.FromArgb(46, 204, 113); // Cash green
            btnCash.Cursor = Cursors.Hand;
            btnCash.Click += (s, e) => SelectCash();
            methodPanel.Controls.Add(btnCash);

            // Details Panel
            detailsPanel = new Panel();
            detailsPanel.Dock = DockStyle.Top;
            detailsPanel.Height = 250;
            detailsPanel.BackColor = Color.FromArgb(245, 245, 245);
            detailsPanel.Padding = new Padding(30);

            groupPaymentDetails = new GroupBox();
            groupPaymentDetails.Text = "Payment Information";
            groupPaymentDetails.Dock = DockStyle.Fill;
            groupPaymentDetails.Font = new Font("Segoe UI", 10);

            // Credit Card Details
            lblCardNumber = new Label();
            lblCardNumber.Text = "Card Number:";
            lblCardNumber.Location = new Point(15, 35);
            lblCardNumber.AutoSize = true;
            lblCardNumber.Font = new Font("Segoe UI", 10);
            groupPaymentDetails.Controls.Add(lblCardNumber);

            txtCardNumber = new TextBox();
            txtCardNumber.Location = new Point(15, 55);
            txtCardNumber.Size = new Size(300, 35);
            txtCardNumber.Font = new Font("Segoe UI", 10);
            txtCardNumber.Text = "1234 5678 9012 3456";
            txtCardNumber.ForeColor = Color.Gray;
            txtCardNumber.Visible = false;
            groupPaymentDetails.Controls.Add(txtCardNumber);

            lblCardName = new Label();
            lblCardName.Text = "Cardholder Name:";
            lblCardName.Location = new Point(330, 35);
            lblCardName.AutoSize = true;
            lblCardName.Font = new Font("Segoe UI", 10);
            groupPaymentDetails.Controls.Add(lblCardName);

            txtCardName = new TextBox();
            txtCardName.Location = new Point(330, 55);
            txtCardName.Size = new Size(300, 35);
            txtCardName.Font = new Font("Segoe UI", 10);
            txtCardName.Text = "John Doe";
            txtCardName.ForeColor = Color.Gray;
            txtCardName.Visible = false;
            groupPaymentDetails.Controls.Add(txtCardName);

            lblExpiry = new Label();
            lblExpiry.Text = "Expiry (MM/YY):";
            lblExpiry.Location = new Point(15, 100);
            lblExpiry.AutoSize = true;
            lblExpiry.Font = new Font("Segoe UI", 10);
            groupPaymentDetails.Controls.Add(lblExpiry);

            txtExpiry = new TextBox();
            txtExpiry.Location = new Point(15, 120);
            txtExpiry.Size = new Size(140, 35);
            txtExpiry.Font = new Font("Segoe UI", 10);
            txtExpiry.Text = "12/25";
            txtExpiry.ForeColor = Color.Gray;
            txtExpiry.Visible = false;
            groupPaymentDetails.Controls.Add(txtExpiry);

            lblCVV = new Label();
            lblCVV.Text = "CVV:";
            lblCVV.Location = new Point(170, 100);
            lblCVV.AutoSize = true;
            lblCVV.Font = new Font("Segoe UI", 10);
            groupPaymentDetails.Controls.Add(lblCVV);

            txtCVV = new TextBox();
            txtCVV.Location = new Point(170, 120);
            txtCVV.Size = new Size(140, 35);
            txtCVV.Font = new Font("Segoe UI", 10);
            txtCVV.Text = "123";
            txtCVV.ForeColor = Color.Gray;
            txtCVV.UseSystemPasswordChar = true;
            txtCVV.Visible = false;
            groupPaymentDetails.Controls.Add(txtCVV);

            // PayPal Details
            lblEmail = new Label();
            lblEmail.Text = "PayPal Email:";
            lblEmail.Location = new Point(15, 35);
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10);
            groupPaymentDetails.Controls.Add(lblEmail);

            txtEmail = new TextBox();
            txtEmail.Location = new Point(15, 55);
            txtEmail.Size = new Size(300, 35);
            txtEmail.Font = new Font("Segoe UI", 10);
            txtEmail.Text = "user@example.com";
            txtEmail.ForeColor = Color.Gray;
            txtEmail.Visible = false;
            groupPaymentDetails.Controls.Add(txtEmail);

            lblPassword = new Label();
            lblPassword.Text = "PayPal Password:";
            lblPassword.Location = new Point(330, 35);
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10);
            groupPaymentDetails.Controls.Add(lblPassword);

            txtPassword = new TextBox();
            txtPassword.Location = new Point(330, 55);
            txtPassword.Size = new Size(300, 35);
            txtPassword.Font = new Font("Segoe UI", 10);
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.Text = "Password";
            txtPassword.ForeColor = Color.Gray;
            txtPassword.Visible = false;
            groupPaymentDetails.Controls.Add(txtPassword);

            detailsPanel.Controls.Add(groupPaymentDetails);

            // Status Label
            lblStatus = new Label();
            lblStatus.Text = "Please select a payment method";
            lblStatus.Dock = DockStyle.Top;
            lblStatus.Height = 40;
            lblStatus.BackColor = Color.FromArgb(255, 250, 200);
            lblStatus.ForeColor = Color.FromArgb(180, 120, 0);
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            lblStatus.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Buttons Panel
            Panel buttonPanel = new Panel();
            buttonPanel.Dock = DockStyle.Bottom;
            buttonPanel.Height = 60;
            buttonPanel.BackColor = Color.FromArgb(240, 240, 240);
            buttonPanel.Padding = new Padding(20);

            btnConfirmPayment = new Button();
            btnConfirmPayment.Text = "Confirm Payment";
            btnConfirmPayment.Size = new Size(150, 40);
            btnConfirmPayment.Location = new Point(400, 10);
            btnConfirmPayment.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnConfirmPayment.FlatStyle = FlatStyle.Flat;
            btnConfirmPayment.FlatAppearance.BorderSize = 0;
            btnConfirmPayment.BackColor = Color.FromArgb(46, 204, 113); // Green
            btnConfirmPayment.ForeColor = Color.White;
            btnConfirmPayment.Cursor = Cursors.Hand;
            btnConfirmPayment.Enabled = false;
            btnConfirmPayment.Click += BtnConfirmPayment_Click;
            buttonPanel.Controls.Add(btnConfirmPayment);

            btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Size = new Size(150, 40);
            btnCancel.Location = new Point(560, 10);
            btnCancel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatAppearance.BorderColor = Color.LightGray;
            btnCancel.BackColor = Color.White;
            btnCancel.ForeColor = Color.Gray;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            buttonPanel.Controls.Add(btnCancel);

            // Add all panels
            this.Controls.Add(buttonPanel);
            this.Controls.Add(detailsPanel);
            this.Controls.Add(lblStatus);
            this.Controls.Add(methodPanel);
            this.Controls.Add(headerPanel);
        }

        private void LoadPaymentMethods()
        {
            // Payment methods are shown in the UI
        }

        private void SelectPayPal()
        {
            _selectedMethod = "PayPal";
            btnPayPal.BackColor = Color.FromArgb(0, 84, 153);
            btnPayPal.ForeColor = Color.White;
            btnCreditCard.BackColor = Color.White;
            btnCreditCard.ForeColor = Color.FromArgb(52, 152, 219);

            // Show PayPal fields
            lblEmail.Visible = true;
            txtEmail.Visible = true;
            lblPassword.Visible = true;
            txtPassword.Visible = true;

            // Hide card fields
            lblCardNumber.Visible = false;
            txtCardNumber.Visible = false;
            lblCardName.Visible = false;
            txtCardName.Visible = false;
            lblExpiry.Visible = false;
            txtExpiry.Visible = false;
            lblCVV.Visible = false;
            txtCVV.Visible = false;

            lblStatus.Text = "✓ PayPal selected - Enter your PayPal email and password";
            lblStatus.BackColor = Color.FromArgb(200, 235, 255);
            lblStatus.ForeColor = Color.FromArgb(0, 84, 153);
            btnConfirmPayment.Enabled = true;

            btnCash.BackColor = Color.White;
            btnCash.ForeColor = Color.FromArgb(46, 204, 113);
        }

        private void SelectCreditCard()
        {
            _selectedMethod = "Credit Card";
            btnCreditCard.BackColor = Color.FromArgb(52, 152, 219);
            btnCreditCard.ForeColor = Color.White;
            btnPayPal.BackColor = Color.White;
            btnPayPal.ForeColor = Color.FromArgb(0, 84, 153);
            btnCash.BackColor = Color.White;
            btnCash.ForeColor = Color.FromArgb(46, 204, 113);

            // Show card fields
            lblCardNumber.Visible = true;
            txtCardNumber.Visible = true;
            lblCardName.Visible = true;
            txtCardName.Visible = true;
            lblExpiry.Visible = true;
            txtExpiry.Visible = true;
            lblCVV.Visible = true;
            txtCVV.Visible = true;

            // Hide PayPal fields
            lblEmail.Visible = false;
            txtEmail.Visible = false;
            lblPassword.Visible = false;
            txtPassword.Visible = false;

            lblStatus.Text = "✓ Credit Card selected - Enter your card details";
            lblStatus.BackColor = Color.FromArgb(200, 235, 255);
            lblStatus.ForeColor = Color.FromArgb(52, 152, 219);
            btnConfirmPayment.Enabled = true;
        }

        private void SelectCash()
        {
            _selectedMethod = "Cash";
            btnCash.BackColor = Color.FromArgb(46, 204, 113);
            btnCash.ForeColor = Color.White;
            btnPayPal.BackColor = Color.White;
            btnPayPal.ForeColor = Color.FromArgb(0, 84, 153);
            btnCreditCard.BackColor = Color.White;
            btnCreditCard.ForeColor = Color.FromArgb(52, 152, 219);

            // Hide all details
            lblEmail.Visible = false;
            txtEmail.Visible = false;
            lblPassword.Visible = false;
            txtPassword.Visible = false;
            lblCardNumber.Visible = false;
            txtCardNumber.Visible = false;
            lblCardName.Visible = false;
            txtCardName.Visible = false;
            lblExpiry.Visible = false;
            txtExpiry.Visible = false;
            lblCVV.Visible = false;
            txtCVV.Visible = false;

            lblStatus.Text = "✓ Cash Payment - Click Confirm to complete the sale";
            lblStatus.BackColor = Color.FromArgb(200, 255, 200);
            lblStatus.ForeColor = Color.FromArgb(0, 100, 0);
            btnConfirmPayment.Enabled = true;
        }

        private void BtnConfirmPayment_Click(object? sender, EventArgs e)
        {
            if (_selectedMethod == "PayPal")
            {
                string email = txtEmail.Text.Trim();
                string password = txtPassword.Text.Trim();
                
                if (string.IsNullOrWhiteSpace(email) || email == "user@example.com" || 
                    string.IsNullOrWhiteSpace(password) || password == "Password")
                {
                    MessageBox.Show("Please enter valid PayPal email and password", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                PaymentDetails = new PaymentInfo
                {
                    PaymentMethod = "PayPal",
                    Email = email,
                    Amount = _totalAmount,
                    TransactionId = "PAYPAL-" + Guid.NewGuid().ToString().Substring(0, 12).ToUpper(),
                    Timestamp = DateTime.Now
                };
            }
            else if (_selectedMethod == "Credit Card")
            {
                string cardNumber = txtCardNumber.Text.Trim().Replace(" ", "");
                string cardName = txtCardName.Text.Trim();
                string expiry = txtExpiry.Text.Trim();
                string cvv = txtCVV.Text.Trim();
                
                if (string.IsNullOrWhiteSpace(cardNumber) || cardNumber.Length < 13 ||
                    string.IsNullOrWhiteSpace(cardName) || cardName == "John Doe" ||
                    string.IsNullOrWhiteSpace(expiry) || expiry == "12/25" ||
                    string.IsNullOrWhiteSpace(cvv) || cvv == "123")
                {
                    MessageBox.Show("Please fill in all card details with valid information", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                PaymentDetails = new PaymentInfo
                {
                    PaymentMethod = "Credit Card",
                    CardNumber = MaskCardNumber(cardNumber),
                    CardHolder = cardName,
                    Amount = _totalAmount,
                    TransactionId = "CARD-" + Guid.NewGuid().ToString().Substring(0, 12).ToUpper(),
                    Timestamp = DateTime.Now
                };
            }
            else if (_selectedMethod == "Cash")
            {
                PaymentDetails = new PaymentInfo
                {
                    PaymentMethod = "Cash",
                    Amount = _totalAmount,
                    TransactionId = "CASH-" + DateTime.Now.Ticks.ToString().Substring(10),
                    Timestamp = DateTime.Now
                };
            }
            else
            {
                MessageBox.Show("Please select a payment method", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private string MaskCardNumber(string cardNumber)
        {
            string cleaned = cardNumber.Replace(" ", "");
            if (cleaned.Length < 4) return cleaned;
            return "****-****-****-" + cleaned.Substring(cleaned.Length - 4);
        }
    }

    public class PaymentInfo
    {
        public string PaymentMethod { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? CardNumber { get; set; }
        public string? CardHolder { get; set; }
        public decimal Amount { get; set; }
        public string TransactionId { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
    }
}
