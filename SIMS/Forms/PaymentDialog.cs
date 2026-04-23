using System;
using System.Diagnostics;
using System.Windows.Forms;
using SIMS.Models;
using SIMS.Services;

using SIMS.Services.Interfaces;

namespace SIMS.Forms
{
    public class PaymentDialog : Form
    {
        private Label lblAmount = null!;
        private Label lblPaymentMethod = null!;
        private Label lblStatus = null!;
        private Button btnBrowseToPayment = null!;
        private Button btnVerifyPayment = null!;
        private Button btnCancel = null!;
        private Panel panelInfo = null!;
        private decimal _amount;
        private int _saleId;
        private string _sessionId = string.Empty;
        private IPaymentService? _paymentService;
        private string? _initializationError;
        public PaymentResult? PaymentResult { get; private set; }

        public PaymentDialog(decimal amount, int saleId)
        {
            _amount = amount;
            _saleId = saleId;
            InitializeComponent();
            InitializePaymentService();
            LoadPaymentPage();
        }

        private void InitializePaymentService()
        {
            try
            {
                _paymentService = new PaymentService();
            }
            catch (Exception ex)
            {
                _initializationError = ex.Message;
                System.Diagnostics.Debug.WriteLine($"Payment Service Error: {ex.Message}");
                _paymentService = null;
            }
        }

        private void InitializeComponent()
        {
            this.lblAmount = new Label();
            this.lblPaymentMethod = new Label();
            this.lblStatus = new Label();
            this.btnBrowseToPayment = new Button();
            this.btnVerifyPayment = new Button();
            this.btnCancel = new Button();
            this.panelInfo = new Panel();

            this.SuspendLayout();

            // Form Settings
            this.Text = "Complete Payment - StockMate";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new System.Drawing.Size(600, 400);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = System.Drawing.Color.White;

            // Panel Info
            panelInfo.Dock = DockStyle.Top;
            panelInfo.Height = 120;
            panelInfo.BackColor = System.Drawing.Color.LightBlue;
            panelInfo.Padding = new Padding(20);

            // Amount Label
            lblAmount.Text = $"Amount Due: ${_amount:N2}";
            lblAmount.Font = new System.Drawing.Font("Segoe UI", 16, System.Drawing.FontStyle.Bold);
            lblAmount.ForeColor = System.Drawing.Color.DarkBlue;
            lblAmount.Location = new System.Drawing.Point(20, 20);
            lblAmount.AutoSize = true;
            panelInfo.Controls.Add(lblAmount);

            // Payment Method Label
            lblPaymentMethod.Text = "Accepted: Credit Card, Debit Card, PayPal";
            lblPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 10);
            lblPaymentMethod.ForeColor = System.Drawing.Color.DarkGreen;
            lblPaymentMethod.Location = new System.Drawing.Point(20, 50);
            lblPaymentMethod.AutoSize = true;
            panelInfo.Controls.Add(lblPaymentMethod);

            // Status Label
            lblStatus.Text = "Status: Ready to pay";
            lblStatus.Font = new System.Drawing.Font("Segoe UI", 10);
            lblStatus.ForeColor = System.Drawing.Color.DarkOrange;
            lblStatus.Location = new System.Drawing.Point(20, 80);
            lblStatus.AutoSize = true;
            panelInfo.Controls.Add(lblStatus);

            this.Controls.Add(panelInfo);

            // Instructions Label
            var lblInstructions = new Label();
            lblInstructions.Text = "Click 'Open Payment' to securely pay via Stripe.\nAfter payment, click 'Verify Payment' to confirm the transaction.";
            lblInstructions.Location = new System.Drawing.Point(20, 150);
            lblInstructions.Size = new System.Drawing.Size(540, 60);
            lblInstructions.AutoSize = false;
            lblInstructions.Font = new System.Drawing.Font("Segoe UI", 10);
            lblInstructions.ForeColor = System.Drawing.Color.Black;
            this.Controls.Add(lblInstructions);

            // Browse Button
            btnBrowseToPayment.Text = "Open Payment Page";
            btnBrowseToPayment.Location = new System.Drawing.Point(50, 230);
            btnBrowseToPayment.Size = new System.Drawing.Size(150, 50);
            btnBrowseToPayment.BackColor = System.Drawing.Color.Green;
            btnBrowseToPayment.ForeColor = System.Drawing.Color.White;
            btnBrowseToPayment.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            btnBrowseToPayment.Click += BtnBrowseToPayment_Click;
            this.Controls.Add(btnBrowseToPayment);

            // Verify Payment Button
            btnVerifyPayment.Text = "Verify Payment";
            btnVerifyPayment.Location = new System.Drawing.Point(220, 230);
            btnVerifyPayment.Size = new System.Drawing.Size(150, 50);
            btnVerifyPayment.BackColor = System.Drawing.Color.Blue;
            btnVerifyPayment.ForeColor = System.Drawing.Color.White;
            btnVerifyPayment.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            btnVerifyPayment.Click += BtnVerifyPayment_Click;
            this.Controls.Add(btnVerifyPayment);

            // Cancel Button
            btnCancel.Text = "Cancel";
            btnCancel.Location = new System.Drawing.Point(390, 230);
            btnCancel.Size = new System.Drawing.Size(150, 50);
            btnCancel.BackColor = System.Drawing.Color.Red;
            btnCancel.ForeColor = System.Drawing.Color.White;
            btnCancel.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            btnCancel.Click += (s, e) => this.Close();
            this.Controls.Add(btnCancel);

            this.ResumeLayout(false);
        }

        private void LoadPaymentPage()
        {
            try
            {
                // Check if payment service initialized successfully
                if (_paymentService == null)
                {
                    lblStatus.Text = "Status: ⚠️ Stripe not configured";
                    lblStatus.ForeColor = System.Drawing.Color.DarkOrange;
                    btnBrowseToPayment.Enabled = false;
                    btnBrowseToPayment.Text = "Stripe Not Configured";
                    btnBrowseToPayment.BackColor = System.Drawing.Color.Gray;
                    
                    MessageBox.Show(
                        $"Payment Gateway Error:\n\n{_initializationError}\n\n" +
                        "Click OK to return and use Demo Mode instead.",
                        "Stripe Configuration Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    
                    this.Close();
                    return;
                }

                lblStatus.Text = "Status: Creating payment session...";
                lblStatus.ForeColor = System.Drawing.Color.DarkOrange;
                Application.DoEvents();

                // Create checkout session
                string successUrl = "about:blank?payment=success";
                string cancelUrl = "about:blank?payment=cancel";
                _sessionId = _paymentService.CreateCheckoutSession(_amount, _saleId, successUrl, cancelUrl);

                lblStatus.Text = "Status: Payment session ready. Click 'Open Payment Page' to pay.";
                lblStatus.ForeColor = System.Drawing.Color.DarkGreen;
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Status: Error - {ex.Message}";
                lblStatus.ForeColor = System.Drawing.Color.Red;
                btnBrowseToPayment.Enabled = false;
            }
        }

        private void BtnBrowseToPayment_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_paymentService == null)
                {
                    MessageBox.Show("Payment service not initialized. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrEmpty(_sessionId))
                {
                    MessageBox.Show("Payment session not initialized. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string checkoutUrl = _paymentService.GetCheckoutUrl(_sessionId);
                Process.Start(new ProcessStartInfo
                {
                    FileName = checkoutUrl,
                    UseShellExecute = true
                });

                lblStatus.Text = "Status: Please complete payment in browser and return here...";
                lblStatus.ForeColor = System.Drawing.Color.DarkOrange;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open payment page: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnVerifyPayment_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_paymentService == null)
                {
                    MessageBox.Show("Payment service not initialized.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrEmpty(_sessionId))
                {
                    MessageBox.Show("No payment session found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                lblStatus.Text = "Status: Verifying payment...";
                lblStatus.ForeColor = System.Drawing.Color.DarkOrange;
                Application.DoEvents();

                PaymentResult = _paymentService.ValidateCheckoutSession(_sessionId, _amount, _saleId);

                if (PaymentResult.Success)
                {
                    lblStatus.Text = $"Status: ✓ Payment Successful via {PaymentResult.PaymentMethod}";
                    lblStatus.ForeColor = System.Drawing.Color.DarkGreen;
                    MessageBox.Show($"Payment successful!\n\nTransaction ID: {PaymentResult.TransactionId}\nMethod: {PaymentResult.PaymentMethod}\nAmount: ${_amount:N2}", 
                        "Payment Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    lblStatus.Text = $"Status: ✗ Payment Failed - {PaymentResult.ErrorMessage}";
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    MessageBox.Show($"Payment failed: {PaymentResult.ErrorMessage}", "Payment Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Status: Error - {ex.Message}";
                lblStatus.ForeColor = System.Drawing.Color.Red;
                MessageBox.Show($"Error verifying payment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
