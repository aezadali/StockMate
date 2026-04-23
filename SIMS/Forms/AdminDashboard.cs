using System;
using System.Drawing;
using System.Windows.Forms;
using SIMS.Models;
using SIMS.Services;
using SIMS.Helpers;

using SIMS.Services.Interfaces;

namespace SIMS.Forms
{
    public class AdminDashboard : Form
    {
        private User _currentUser;
        private IProductService _productService;
        private IAuthService _authService;
        private ISalesService _salesService;
        private DataGridView gridMain = null!;
        private Button btnAddProduct = null!;
        private Button btnAddShopkeeper = null!;
        private Button btnViewProducts = null!;
        private Button btnViewShopkeepers = null!;
        private Button btnViewSales = null!;
        private Button btnViewAnalytics = null!;
        private Button btnRefresh = null!;
        private Panel sidebar = null!;
        private Panel header = null!;
        private Panel contentPanel = null!;
        private AnalyticsDashboardControl analyticsControl = null!;
        private Label lblHeaderInfo = null!;
        private Label lblSummary = null!;
        private string _currentView = "Products";
        
        public AdminDashboard(User user)
        {
            _currentUser = user;
            _productService = new ProductService();
            _authService = new AuthService();
            _salesService = new SalesService();
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.gridMain = new System.Windows.Forms.DataGridView();
            this.btnAddProduct = new System.Windows.Forms.Button();
            this.btnAddShopkeeper = new System.Windows.Forms.Button();
            this.btnViewProducts = new System.Windows.Forms.Button();
            this.btnViewShopkeepers = new System.Windows.Forms.Button();
            this.btnViewSales = new System.Windows.Forms.Button();
            this.btnViewAnalytics = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.sidebar = new Panel();
            this.header = new Panel();
            this.contentPanel = new Panel();
            this.analyticsControl = new AnalyticsDashboardControl();
            this.lblHeaderInfo = new Label();
            this.lblSummary = new Label();
            
            ((System.ComponentModel.ISupportInitialize)(this.gridMain)).BeginInit();
            this.SuspendLayout();

            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.BackColor = UIHelper.BackgroundColor;
            this.WindowState = FormWindowState.Maximized;

            // Sidebar
            this.sidebar.Dock = DockStyle.Left;
            this.sidebar.Width = 240;
            this.sidebar.BackColor = UIHelper.SecondaryColor;

            // Header
            this.header.Dock = DockStyle.Top;
            this.header.Height = 60;
            this.header.BackColor = Color.White;

            // Header Info
            this.lblHeaderInfo.Text = $"ADMIN DASHBOARD | User: {_currentUser.Username.ToUpper()}";
            UIHelper.StyleLabel(lblHeaderInfo, true);
            this.lblHeaderInfo.Location = new Point(260, 15);
            this.lblHeaderInfo.AutoSize = true;

            // Header Logout Button (Swift Switch)
            var btnLogoutHeader = new Button();
            btnLogoutHeader.Text = "Switch User / Logout";
            btnLogoutHeader.Size = new Size(160, 35);
            btnLogoutHeader.Location = new Point(this.ClientSize.Width - 180, 12);
            btnLogoutHeader.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            UIHelper.StyleButton(btnLogoutHeader, false);
            btnLogoutHeader.BackColor = Color.IndianRed;
            btnLogoutHeader.Click += (s, e) => this.Close();
            this.header.Controls.Add(btnLogoutHeader);

            // Buttons (In Sidebar)
            this.btnViewProducts.Text = "Products List";
            this.btnViewProducts.Size = new Size(220, 45);
            this.btnViewProducts.Location = new Point(10, 80);
            UIHelper.StyleButton(btnViewProducts, true);
            this.btnViewProducts.Click += (s, e) => { _currentView = "Products"; LoadData(); };

            this.btnViewShopkeepers.Text = "Shopkeepers List";
            this.btnViewShopkeepers.Size = new Size(220, 45);
            this.btnViewShopkeepers.Location = new Point(10, 130);
            UIHelper.StyleButton(btnViewShopkeepers, false);
            this.btnViewShopkeepers.Click += (s, e) => { _currentView = "Shopkeepers"; LoadData(); };

            this.btnViewSales.Text = "Sales History";
            this.btnViewSales.Size = new Size(220, 45);
            this.btnViewSales.Location = new Point(10, 180);
            UIHelper.StyleButton(btnViewSales, false);
            this.btnViewSales.Click += (s, e) => { _currentView = "Sales"; LoadData(); };

            this.btnViewAnalytics.Text = "Analytics & Reports";
            this.btnViewAnalytics.Size = new Size(220, 45);
            this.btnViewAnalytics.Location = new Point(10, 230);
            UIHelper.StyleButton(btnViewAnalytics, false);
            this.btnViewAnalytics.BackColor = Color.FromArgb(60, 60, 65);
            this.btnViewAnalytics.Click += (s, e) => { _currentView = "Analytics"; LoadData(); };

            this.btnAddProduct.Text = "Add Product";
            this.btnAddProduct.Size = new Size(220, 45);
            this.btnAddProduct.Location = new Point(10, 300);
            UIHelper.StyleButton(btnAddProduct);
            this.btnAddProduct.Click += new System.EventHandler(this.btnAddProduct_Click);

            this.btnAddShopkeeper.Text = "Add Shopkeeper";
            this.btnAddShopkeeper.Size = new Size(220, 45);
            this.btnAddShopkeeper.Location = new Point(10, 350);
            UIHelper.StyleButton(btnAddShopkeeper);
            this.btnAddShopkeeper.Click += new System.EventHandler(this.btnAddShopkeeper_Click);

            this.btnRefresh.Text = "Refresh Data";
            this.btnRefresh.Size = new Size(220, 45);
            this.btnRefresh.Location = new Point(10, 420);
            UIHelper.StyleButton(btnRefresh, false);
            this.btnRefresh.Click += (s, e) => LoadData();

            // Summary Label
            this.lblSummary.Location = new Point(220, 600);
            this.lblSummary.Size = new Size(600, 40);
            this.lblSummary.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            this.lblSummary.ForeColor = UIHelper.SecondaryColor;
            this.lblSummary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            // Add Sidebar Controls
            sidebar.Controls.Add(btnViewProducts);
            sidebar.Controls.Add(btnViewShopkeepers);
            sidebar.Controls.Add(btnViewSales);
            sidebar.Controls.Add(btnViewAnalytics);
            sidebar.Controls.Add(btnAddProduct);
            sidebar.Controls.Add(btnAddShopkeeper);
            sidebar.Controls.Add(btnRefresh);

            var lblLogo = new Label { Text = "StockMate", ForeColor = Color.White, Font = new Font("Segoe UI", 24, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true };
            sidebar.Controls.Add(lblLogo);

            // contentPanel
            this.contentPanel.Location = new System.Drawing.Point(240, 60);
            this.contentPanel.Size = new System.Drawing.Size(960, 640);
            this.contentPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.contentPanel.BackColor = UIHelper.BackgroundColor;
            
            // gridMain
            this.gridMain.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridMain.Dock = DockStyle.Fill;
            this.gridMain.Name = "gridMain";
            this.gridMain.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.gridMain.CellClick += GridMain_CellClick;
            UIHelper.StyleGrid(gridMain);

            // analyticsControl
            this.analyticsControl.Dock = DockStyle.Fill;
            this.analyticsControl.Visible = false;

            this.contentPanel.Controls.Add(this.gridMain);
            this.contentPanel.Controls.Add(this.analyticsControl);

            // AdminDashboard
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.lblHeaderInfo);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.header);
            this.Controls.Add(this.sidebar);
            this.Text = "StockMate - Admin Dashboard";
            
            ((System.ComponentModel.ISupportInitialize)(this.gridMain)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadData()
        {
            gridMain.DataSource = null;
            gridMain.Columns.Clear();
            lblSummary.Text = "";

            if (_currentView == "Products")
            {
                gridMain.Visible = true;
                analyticsControl.Visible = false;
                gridMain.DataSource = _productService.GetAllProducts();
            }
            else if (_currentView == "Shopkeepers")
            {
                gridMain.Visible = true;
                analyticsControl.Visible = false;
                gridMain.DataSource = _authService.GetAllShopkeepers();
            }
            else if (_currentView == "Sales")
            {
                gridMain.Visible = true;
                analyticsControl.Visible = false;
                var sales = _salesService.GetAllSales();
                gridMain.DataSource = sales;
                decimal total = 0;
                foreach(var s in sales) total += s.TotalAmount;
                lblSummary.Text = $"TOTAL SALES: Rs. {total:N2}";
            }
            else if (_currentView == "Analytics")
            {
                gridMain.Visible = false;
                analyticsControl.Visible = true;
                analyticsControl.LoadAnalyticsData();
                lblSummary.Text = "Analytics Overview";
            }
            
            // Add Action Columns
            if (_currentView == "Products")
            {
                var editCol = new DataGridViewButtonColumn();
                editCol.Name = "Edit";
                editCol.HeaderText = "Action";
                editCol.Text = "EDIT";
                editCol.UseColumnTextForButtonValue = true;
                editCol.FlatStyle = FlatStyle.Flat;
                editCol.DefaultCellStyle.BackColor = UIHelper.PrimaryColor;
                editCol.DefaultCellStyle.ForeColor = Color.White;
                gridMain.Columns.Add(editCol);
            }

            var delCol = new DataGridViewButtonColumn();
            delCol.Name = "Delete";
            delCol.HeaderText = "Action";
            delCol.Text = "DELETE";
            delCol.UseColumnTextForButtonValue = true;
            delCol.FlatStyle = FlatStyle.Flat;
            delCol.DefaultCellStyle.BackColor = Color.IndianRed;
            delCol.DefaultCellStyle.ForeColor = Color.White;
            gridMain.Columns.Add(delCol);
        }

        private void GridMain_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Handle Delete
            if (e.ColumnIndex == gridMain.Columns["Delete"].Index)
            {
                if (_currentView == "Products")
                {
                    var product = (Product)gridMain.Rows[e.RowIndex].DataBoundItem;
                    if (product != null)
                    {
                        var confirm = MessageBox.Show($"Are you sure you want to permanently delete: {product.Name}?", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                        if (confirm == DialogResult.Yes)
                        {
                            _productService.DeleteProduct(product.Id);
                            LoadData();
                        }
                    }
                }
                else
                {
                    var user = (User)gridMain.Rows[e.RowIndex].DataBoundItem;
                    if (user != null)
                    {
                        var confirm = MessageBox.Show($"Are you sure you want to permanently delete shopkeeper: {user.Username}?", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                        if (confirm == DialogResult.Yes)
                        {
                            _authService.DeleteUser(user.Id);
                            LoadData();
                        }
                    }
                }
            }
            // Handle Edit (Products Only)
            else if (_currentView == "Products" && e.ColumnIndex == gridMain.Columns["Edit"].Index)
            {
                var product = (Product)gridMain.Rows[e.RowIndex].DataBoundItem;
                if (product != null)
                {
                    if (new ProductForm(product).ShowDialog() == DialogResult.OK)
                    {
                        LoadData();
                    }
                }
            }
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
             new ProductForm().ShowDialog();
             _currentView = "Products";
             LoadData();
        }

        private void btnAddShopkeeper_Click(object sender, EventArgs e)
        {
             new ShopkeeperForm().ShowDialog();
             _currentView = "Shopkeepers";
             LoadData();
        }
    }
}
