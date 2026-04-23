using System;
using System.Drawing;
using System.Windows.Forms;
using SIMS.Services;
using SIMS.Models;
using SIMS.Helpers;

using SIMS.Services.Interfaces;

namespace SIMS.Forms
{
    public class ProductForm : Form
    {
        private IProductService _productService;
        private Product? _existingProduct;
        private TextBox txtName = null!, txtSKU = null!, txtCategory = null!, txtPrice = null!, txtStock = null!;
        private Button btnSave = null!;
        private Button btnCancel = null!;

        public ProductForm(Product? product = null)
        {
            _productService = new ProductService();
            _existingProduct = product;
            InitializeComponent();
            
            if (_existingProduct != null)
            {
                this.Text = "Edit Product";
                txtName.Text = _existingProduct.Name;
                txtSKU.Text = _existingProduct.SKU;
                txtCategory.Text = _existingProduct.Category;
                txtPrice.Text = _existingProduct.Price.ToString();
                txtStock.Text = _existingProduct.StockQuantity.ToString();
            }
        }

        private void InitializeComponent()
        {
            this.txtName = new TextBox();
            this.txtSKU = new TextBox();
            this.txtCategory = new TextBox();
            this.txtPrice = new TextBox();
            this.txtStock = new TextBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();

            this.SuspendLayout();

            // Form Defaults
            this.Text = "Add Product";
            this.ClientSize = new System.Drawing.Size(400, 350);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = UIHelper.BackgroundColor;

            int labelX = 30;
            int inputX = 120;
            int startY = 30;
            int gap = 40;

            // Labels & Inputs
            AddControl("Name:", txtName, labelX, inputX, startY);
            AddControl("SKU:", txtSKU, labelX, inputX, startY + gap);
            AddControl("Category:", txtCategory, labelX, inputX, startY + gap * 2);
            AddControl("Price:", txtPrice, labelX, inputX, startY + gap * 3);
            AddControl("Stock:", txtStock, labelX, inputX, startY + gap * 4);

            // Buttons
            this.btnSave.Text = "SAVE";
            this.btnSave.Location = new System.Drawing.Point(inputX, startY + gap * 5 + 10);
            this.btnSave.Size = new System.Drawing.Size(100, 40);
            UIHelper.StyleButton(btnSave, true);
            this.btnSave.Click += BtnSave_Click;

            this.btnCancel.Text = "CANCEL";
            this.btnCancel.Location = new System.Drawing.Point(inputX + 110, startY + gap * 5 + 10);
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
                if (string.IsNullOrWhiteSpace(txtName.Text)) throw new Exception("Name is required.");
                if (string.IsNullOrWhiteSpace(txtSKU.Text)) throw new Exception("SKU is required.");
                
                if (!decimal.TryParse(txtPrice.Text, out decimal price)) throw new Exception("Invalid Price.");
                if (!int.TryParse(txtStock.Text, out int stock)) throw new Exception("Invalid Stock Quantity.");

                var p = new Product
                {
                    Id = _existingProduct?.Id ?? 0,
                    Name = txtName.Text.Trim(),
                    SKU = txtSKU.Text.Trim(),
                    Category = txtCategory.Text.Trim(),
                    Price = price,
                    StockQuantity = stock
                };
                
                if (_existingProduct == null)
                {
                    _productService.AddProduct(p);
                    MessageBox.Show("Product Added Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _productService.UpdateProduct(p);
                    MessageBox.Show("Product Updated Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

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
