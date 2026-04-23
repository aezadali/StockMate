using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using SIMS.Models;

namespace SIMS.Forms
{
    public class ReceiptForm : Form
    {
        private TextBox txtReceipt = null!;
        private Button btnPrint = null!;
        private Button btnClose = null!;
        private Button btnSaveReceipt = null!;
        private SaveFileDialog saveFileDialog = null!;

        private string _receiptContent = string.Empty;
        private DateTime _receiptDate;

        public ReceiptForm(
            int saleId,
            decimal totalAmount,
            List<SaleItem> items,
            string paymentMethod,
            string transactionId,
            string customerName,
            string customerPhone,
            string customerEmail,
            string soldByUsername)
        {
            _receiptDate = DateTime.Now;
            _receiptContent = GenerateReceipt(saleId, totalAmount, items, paymentMethod, transactionId, customerName, customerPhone, customerEmail, soldByUsername);
            InitializeComponent();
            PopulateReceipt();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "Sales Receipt - StockMate";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new System.Drawing.Size(750, 700);
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10);

            // Top Header Panel
            Panel headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 80;
            headerPanel.BackColor = Color.FromArgb(41, 128, 185); // Professional blue
            headerPanel.Padding = new Padding(20);

            Label lblTitle = new Label();
            lblTitle.Text = "Sales Receipt";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 10);
            headerPanel.Controls.Add(lblTitle);

            Label lblSubtitle = new Label();
            lblSubtitle.Text = "Thank you for your purchase!";
            lblSubtitle.Font = new Font("Segoe UI", 11);
            lblSubtitle.ForeColor = Color.White;
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(20, 45);
            headerPanel.Controls.Add(lblSubtitle);

            // Receipt TextBox
            txtReceipt = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                Location = new Point(20, 100),
                Size = new System.Drawing.Size(710, 450),
                Font = new System.Drawing.Font("Courier New", 9),
                BackColor = Color.FromArgb(250, 250, 250),
                ForeColor = Color.FromArgb(40, 40, 40),
                ScrollBars = ScrollBars.Vertical,
                WordWrap = false,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Buttons Panel
            Panel buttonPanel = new Panel();
            buttonPanel.Dock = DockStyle.Bottom;
            buttonPanel.Height = 65;
            buttonPanel.BackColor = Color.FromArgb(240, 240, 240);
            buttonPanel.Padding = new Padding(20);
            buttonPanel.BorderStyle = BorderStyle.FixedSingle;

            // Print Button - Green
            btnPrint = new Button
            {
                Text = "🖨️  Print Receipt",
                Location = new Point(20, 12),
                Size = new System.Drawing.Size(150, 40),
                BackColor = Color.FromArgb(46, 204, 113), // Green
                ForeColor = Color.White,
                Font = new System.Drawing.Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.Click += BtnPrint_Click;
            buttonPanel.Controls.Add(btnPrint);

            // Save Button - Blue
            btnSaveReceipt = new Button
            {
                Text = "💾  Save as Text",
                Location = new Point(180, 12),
                Size = new System.Drawing.Size(150, 40),
                BackColor = Color.FromArgb(52, 152, 219), // Blue
                ForeColor = Color.White,
                Font = new System.Drawing.Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSaveReceipt.FlatAppearance.BorderSize = 0;
            btnSaveReceipt.Click += BtnSaveReceipt_Click;
            buttonPanel.Controls.Add(btnSaveReceipt);

            // Email Button - Orange
            Button btnEmail = new Button
            {
                Text = "📧  Email Receipt",
                Location = new Point(340, 12),
                Size = new System.Drawing.Size(150, 40),
                BackColor = Color.FromArgb(230, 126, 34), // Orange
                ForeColor = Color.White,
                Font = new System.Drawing.Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnEmail.FlatAppearance.BorderSize = 0;
            btnEmail.Click += (s, e) => MessageBox.Show("Email functionality coming soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            buttonPanel.Controls.Add(btnEmail);

            // Close Button - Gray
            btnClose = new Button
            {
                Text = "✕  Close",
                Location = new Point(560, 12),
                Size = new System.Drawing.Size(150, 40),
                BackColor = Color.FromArgb(149, 165, 166), // Gray
                ForeColor = Color.White,
                Font = new System.Drawing.Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();
            buttonPanel.Controls.Add(btnClose);

            saveFileDialog = new SaveFileDialog
            {
                Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
                Title = "Save Receipt As",
                DefaultExt = "txt"
            };

            this.Controls.Add(buttonPanel);
            this.Controls.Add(txtReceipt);
            this.Controls.Add(headerPanel);

            this.ResumeLayout(false);
        }

        private void PopulateReceipt()
        {
            txtReceipt.Text = _receiptContent;
        }

        private string GenerateReceipt(
            int saleId,
            decimal totalAmount,
            List<SaleItem> items,
            string paymentMethod,
            string transactionId,
            string customerName,
            string customerPhone,
            string customerEmail,
            string soldByUsername)
        {
            string receipt = "";

            // Header with styling
            receipt += "╔═══════════════════════════════════════════════════════════╗\n";
            receipt += "║                SALES INVOICE - STOCKMATE                   ║\n";
            receipt += "║          Smart Inventory & Tracking Mate                   ║\n";
            receipt += "║             Your Premium POS Solution                      ║\n";
            receipt += "╚═══════════════════════════════════════════════════════════╝\n\n";

            // Store Info
            receipt += "┌─────────────────────────────────────────────────────────────┐\n";
            receipt += "│ STORE INFORMATION                                           │\n";
            receipt += "├─────────────────────────────────────────────────────────────┤\n";
            receipt += "│ Store Name: StockMate Point of Sale                         │\n";
            receipt += "│ Address: [Your Store Address]                               │\n";
            receipt += "│ Phone: [Your Store Phone]                                   │\n";
            receipt += "└─────────────────────────────────────────────────────────────┘\n\n";

            // Invoice Details
            receipt += "┌─────────────────────────────────────────────────────────────┐\n";
            receipt += "│ TRANSACTION DETAILS                                         │\n";
            receipt += "├─────────────────────────────────────────────────────────────┤\n";
            receipt += $"│ Invoice #:        {saleId,-45} │\n";
            receipt += $"│ Date & Time:      {_receiptDate:yyyy-MM-dd HH:mm:ss,-36} │\n";
            receipt += $"│ Sold By:          {soldByUsername,-45} │\n";
            receipt += $"│ Payment Method:   {GetPaymentMethodIcon(paymentMethod)} {paymentMethod,-42} │\n";
            receipt += $"│ Transaction ID:   {transactionId,-45} │\n";
            receipt += "└─────────────────────────────────────────────────────────────┘\n\n";

            // Customer Info
            if (!string.IsNullOrEmpty(customerName))
            {
                receipt += "┌─────────────────────────────────────────────────────────────┐\n";
                receipt += "│ CUSTOMER INFORMATION                                        │\n";
                receipt += "├─────────────────────────────────────────────────────────────┤\n";
                receipt += $"│ Name:             {customerName,-45} │\n";
                if (!string.IsNullOrEmpty(customerPhone))
                    receipt += $"│ Phone:            {customerPhone,-45} │\n";
                if (!string.IsNullOrEmpty(customerEmail))
                    receipt += $"│ Email:            {customerEmail,-45} │\n";
                receipt += "└─────────────────────────────────────────────────────────────┘\n\n";
            }

            // Items
            receipt += "┌─────────────────────────────────────────────────────────────┐\n";
            receipt += "│ ITEMS PURCHASED                                             │\n";
            receipt += "├─────────────────────────────────────────────────────────────┤\n";
            receipt += String.Format("│ {0,-30} {1,8} {2,12} {3,12} │\n",
                "PRODUCT", "QTY", "UNIT PRICE", "TOTAL");
            receipt += "├─────────────────────────────────────────────────────────────┤\n";

            decimal subtotal = 0;
            foreach (var item in items)
            {
                decimal itemTotal = item.SubTotal;
                subtotal += itemTotal;
                receipt += String.Format("│ {0,-30} {1,8} Rs.{2,10:0.00} Rs.{3,10:0.00} │\n",
                    TruncateString(item.ProductName, 28),
                    item.Quantity,
                    item.UnitPrice,
                    itemTotal);
            }

            receipt += "├─────────────────────────────────────────────────────────────┤\n";

            // Financial Summary
            decimal tax = subtotal * 0.08m; // 8% tax
            decimal finalTotal = subtotal + tax;

            receipt += String.Format("│ {0,-30} {1,32} Rs.{2,10:0.00} │\n", "", "SUBTOTAL:", subtotal);
            receipt += String.Format("│ {0,-30} {1,32} Rs.{2,10:0.00} │\n", "", "TAX (8%):", tax);
            receipt += "╞═════════════════════════════════════════════════════════════╡\n";
            receipt += String.Format("│ {0,-30} {1,32} Rs.{2,10:0.00} │\n", "", "TOTAL AMOUNT:", finalTotal);
            receipt += "│                                                             │\n";
            receipt += String.Format("│ Amount Tendered:  Rs.{0,-49:0.00}│\n", finalTotal);
            receipt += "│ Change Amount:    Rs.0.00                                    │\n";
            receipt += String.Format("│ Payment Status:   PAID                                      │\n");
            receipt += "└─────────────────────────────────────────────────────────────┘\n\n";

            // Notes
            receipt += "╔═══════════════════════════════════════════════════════════╗\n";
            receipt += "║         Thank you for shopping at StockMate!              ║\n";
            receipt += "║            We appreciate your business!                   ║\n";
            receipt += "║           Please visit us again soon!                     ║\n";
            receipt += "║                                                           ║\n";
            receipt += "║   For support: contact@stockmate.local                    ║\n";
            receipt += "║   Website: www.stockmate-pos.local                        ║\n";
            receipt += "╚═══════════════════════════════════════════════════════════╝\n\n";
            receipt += "═══════════════════════════════════════════════════════════════\n\n";

            return receipt;
        }

        private string GetPaymentMethodIcon(string paymentMethod)
        {
            return paymentMethod.ToLower() switch
            {
                "credit card" => "💳",
                "paypal" => "🔵",
                "card" => "💳",
                "demo" => "🔒",
                _ => "💰"
            };
        }

        private string TruncateString(string text, int maxLength)
        {
            if (text.Length <= maxLength)
                return text;
            return text.Substring(0, maxLength - 3) + "...";
        }

        private void BtnPrint_Click(object? sender, EventArgs e)
        {
            try
            {
                PrintDialog printDialog = new PrintDialog();
                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    PrintDocument printDoc = new PrintDocument();
                    printDoc.PrintPage += (s, args) =>
                    {
                        string[] lines = txtReceipt.Text.Split('\n');
                        float yPosition = 10;
                        float lineHeight = 15;
                        Font printFont = new Font("Courier New", 9);

                        foreach (string line in lines)
                        {
                            if (yPosition + lineHeight > args.MarginBounds.Height)
                            {
                                args.HasMorePages = true;
                                yPosition = 10;
                                continue;
                            }

                            args.Graphics.DrawString(line, printFont, Brushes.Black,
                                new PointF(args.MarginBounds.Left, yPosition));
                            yPosition += lineHeight;
                        }

                        args.HasMorePages = false;
                    };

                    printDoc.PrinterSettings = printDialog.PrinterSettings;
                    printDoc.Print();
                    MessageBox.Show("Receipt printed successfully!", "Print Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Print error: {ex.Message}", "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSaveReceipt_Click(object? sender, EventArgs e)
        {
            try
            {
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    System.IO.File.WriteAllText(saveFileDialog.FileName, txtReceipt.Text);
                    MessageBox.Show($"Receipt saved successfully to:\n{saveFileDialog.FileName}", 
                        "Save Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Save error: {ex.Message}", "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
