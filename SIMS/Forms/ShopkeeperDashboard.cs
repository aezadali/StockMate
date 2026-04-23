using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SIMS.Models;
using SIMS.Services;
using SIMS.Helpers;
using System.Linq;

using SIMS.Services.Interfaces;

namespace SIMS.Forms
{
    public class ShopkeeperDashboard : Form
    {
        private User _currentUser;
        private IProductService _productService;
        private ISalesService _salesService;
        private DataGridView gridProducts = null!;
        private DataGridView gridCart = null!;
        private Button btnAddToCart = null!;
        private Button btnCheckout = null!;
        private Label lblTotal = null!;
        private Label lblProductsTitle = null!;
        private Label lblCartTitle = null!;
        private Panel header = null!;
        private Panel footer = null!;
        private List<SaleItem> _cartItems;

        public ShopkeeperDashboard(User user)
        {
            _currentUser = user;
            _productService = new ProductService();
            _salesService = new SalesService();
            _cartItems = new List<SaleItem>();
            InitializeComponent();
            LoadProducts();
        }

        private void InitializeComponent()
        {
            this.gridProducts = new DataGridView();
            this.gridCart = new DataGridView();
            this.btnAddToCart = new Button();
            this.btnCheckout = new Button();
            this.lblTotal = new Label();
            this.lblProductsTitle = new Label();
            this.lblCartTitle = new Label();
            this.header = new Panel();
            this.footer = new Panel();

            ((System.ComponentModel.ISupportInitialize)(this.gridProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridCart)).BeginInit();
            this.SuspendLayout();

            this.WindowState = FormWindowState.Maximized;
            this.BackColor = UIHelper.BackgroundColor;

            // Header
            header.Dock = DockStyle.Top;
            header.Height = 60;
            header.BackColor = UIHelper.PrimaryColor;
            var lblTitle = new Label { Text = "StockMate Point of Sale", ForeColor = Color.White, Font = UIHelper.HeaderFont, AutoSize = true, Location = new Point(20, 15) };
            var lblUser = new Label { Text = $"Clerk: {_currentUser.Username}", ForeColor = Color.White, Font = UIHelper.MainFont, AutoSize = true, Location = new Point(900, 20), Anchor = AnchorStyles.Right | AnchorStyles.Top }; // Shifted left to fit logout
            
            var btnLogout = new Button();
            btnLogout.Text = "Switch User";
            btnLogout.Size = new Size(120, 35);
            btnLogout.Location = new Point(1050, 12);
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            UIHelper.StyleButton(btnLogout, false);
            btnLogout.BackColor = Color.IndianRed;
            btnLogout.Click += (s, e) => this.Close();

            header.Controls.Add(lblTitle);
            header.Controls.Add(lblUser);
            header.Controls.Add(btnLogout);

            // Ensure lblUser doesn't overlap with lblTitle
            lblUser.Location = new Point(Math.Max(lblTitle.Right + 50, 900), 20);

            // Products Section
            lblProductsTitle.Text = "Available Products";
            UIHelper.StyleLabel(lblProductsTitle, true);
            lblProductsTitle.Location = new Point(20, 80);
            lblProductsTitle.AutoSize = true;

            gridProducts.Location = new Point(20, 110);
            gridProducts.Size = new Size(600, 600);
            gridProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            gridProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridProducts.MultiSelect = false;
            UIHelper.StyleGrid(gridProducts);

            // Add Button
            btnAddToCart.Text = "Add to Cart >";
            UIHelper.StyleButton(btnAddToCart);
            btnAddToCart.Location = new Point(640, 300);
            btnAddToCart.Size = new Size(120, 50);
            btnAddToCart.Click += BtnAddToCart_Click;

            // Cart Section
            lblCartTitle.Text = "Shopping Cart";
            UIHelper.StyleLabel(lblCartTitle, true);
            lblCartTitle.Location = new Point(780, 80);
            lblCartTitle.AutoSize = true;

            gridCart.Location = new Point(780, 110);
            gridCart.Size = new Size(500, 450);
            gridCart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridCart.CellClick += GridCart_CellClick;
            UIHelper.StyleGrid(gridCart);

            // Total & Checkout
            lblTotal.Text = "Total: Rs.0.00";
            lblTotal.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTotal.ForeColor = UIHelper.SecondaryColor;
            lblTotal.Location = new Point(780, 580);
            lblTotal.AutoSize = true;
            lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            btnCheckout.Text = "COMPLETE SALE";
            UIHelper.StyleButton(btnCheckout);
            btnCheckout.BackColor = Color.Green;
            btnCheckout.Location = new Point(780, 630);
            btnCheckout.Size = new Size(250, 60);
            btnCheckout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCheckout.Click += BtnCheckout_Click;

            // ShopkeeperDashboard
            this.ClientSize = new System.Drawing.Size(1300, 750);
            this.Controls.Add(header);
            this.Controls.Add(lblProductsTitle);
            this.Controls.Add(gridProducts);
            this.Controls.Add(btnAddToCart);
            this.Controls.Add(lblCartTitle);
            this.Controls.Add(gridCart);
            this.Controls.Add(lblTotal);
            this.Controls.Add(btnCheckout);
            this.Text = "StockMate - Shopkeeper Dashboard";

            ((System.ComponentModel.ISupportInitialize)(this.gridProducts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridCart)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadProducts()
        {
            gridProducts.DataSource = _productService.GetAllProducts();
        }

        private void BtnAddToCart_Click(object sender, EventArgs e)
        {
            if (gridProducts.CurrentRow != null)
            {
                var product = gridProducts.CurrentRow.DataBoundItem as Product;
                if (product == null || product.StockQuantity <= 0)
                {
                    MessageBox.Show("Out of Stock!");
                    return;
                }

                var existing = _cartItems.FirstOrDefault(x => x.ProductId == product.Id);
                if (existing != null)
                {
                    if (existing.Quantity < product.StockQuantity)
                    {
                        existing.Quantity++;
                    }
                    else
                    {
                        MessageBox.Show("Stock limit reached!");
                    }
                }
                else
                {
                    _cartItems.Add(new SaleItem
                    {
                        ProductId = product.Id,
                        ProductName = product.Name,
                        UnitPrice = product.Price,
                        Quantity = 1
                    });
                }
                RefreshCart();
            }
        }

        private void RefreshCart()
        {
            gridCart.DataSource = null;
            gridCart.Columns.Clear();
            gridCart.DataSource = _cartItems;
            
            if (_cartItems.Count > 0)
            {
                var removeCol = new DataGridViewButtonColumn();
                removeCol.Name = "Remove";
                removeCol.HeaderText = "Action";
                removeCol.Text = "REMOVE";
                removeCol.UseColumnTextForButtonValue = true;
                removeCol.FlatStyle = FlatStyle.Flat;
                removeCol.DefaultCellStyle.BackColor = Color.IndianRed;
                removeCol.DefaultCellStyle.ForeColor = Color.White;
                gridCart.Columns.Add(removeCol);
            }

            lblTotal.Text = "Total: Rs." + _cartItems.Sum(x => x.SubTotal).ToString("N2");
        }

        private void GridCart_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            
            if (gridCart.Columns[e.ColumnIndex].Name == "Remove")
            {
                _cartItems.RemoveAt(e.RowIndex);
                RefreshCart();
            }
        }

        private void BtnCheckout_Click(object sender, EventArgs e)
        {
            if (_cartItems.Count == 0) return;

            decimal totalAmount = _cartItems.Sum(x => x.SubTotal);

            // Step 1: Show new Payment Method Form
            using (var paymentMethodForm = new PaymentMethodForm(totalAmount))
            {
                DialogResult result = paymentMethodForm.ShowDialog(this);

                if (result != DialogResult.OK || paymentMethodForm.PaymentDetails == null)
                {
                    MessageBox.Show("Payment cancelled. Sale not completed.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string paymentMethod = paymentMethodForm.PaymentDetails.PaymentMethod;
                string transactionId = paymentMethodForm.PaymentDetails.TransactionId;

                // Step 2: Process the sale
                var sale = new Sale
                {
                    Date = DateTime.Now,
                    TotalAmount = totalAmount,
                    SoldByUserId = _currentUser.Id,
                    PaymentStatus = "Completed",
                    StripeTransactionId = transactionId,
                    PaymentMethod = paymentMethod
                };

                try
                {
                    _salesService.ProcessSale(sale, _cartItems, new Models.PaymentResult
                    {
                        Success = true,
                        TransactionId = transactionId,
                        PaymentMethod = paymentMethod
                    });

                    // Step 3: Collect customer information
                    string customerName = string.Empty;
                    string customerPhone = string.Empty;
                    string customerEmail = string.Empty;

                    using (var customerDialog = new CustomerInfoDialog())
                    {
                        if (customerDialog.ShowDialog(this) == DialogResult.OK)
                        {
                            customerName = customerDialog.CustomerName;
                            customerPhone = customerDialog.CustomerPhone;
                            customerEmail = customerDialog.CustomerEmail;
                        }
                    }

                    // Step 4: Show professional receipt
                    using (var receiptForm = new ReceiptForm(
                        saleId: (int)(DateTime.Now.Ticks % 100000),
                        totalAmount: totalAmount,
                        items: _cartItems,
                        paymentMethod: paymentMethod,
                        transactionId: transactionId,
                        customerName: customerName,
                        customerPhone: customerPhone,
                        customerEmail: customerEmail,
                        soldByUsername: _currentUser.Username))
                    {
                        receiptForm.ShowDialog(this);
                    }

                    _cartItems.Clear();
                    RefreshCart();
                    LoadProducts();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error processing sale: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


    }
}
