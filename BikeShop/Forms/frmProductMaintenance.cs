using BikeShop.Business.Services;
using BikeShop.Data.Repositories;
using BikeShop.Entities;
using BikeShop.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace BikeShop.Forms
{
    public partial class frmProductMaintenance : Form
    {
        private int? selectedProductId = null;

        [System.Runtime.InteropServices.DllImport("gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(
            int nLeftRect,
            int nTopRect,
            int nRightRect,
            int nBottomRect,
            int nWidthEllipse,
            int nHeightEllipse
        );

        public frmProductMaintenance()
        {
            InitializeComponent();
            FormCaptionBackColor = Color.FromArgb(31, 78, 121);
            FormCaptionTextColor = Color.White;

            btnAdd.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, btnAdd.Width, btnAdd.Height, 15, 15)
            );

            btnUpdate.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, btnUpdate.Width, btnUpdate.Height, 15, 15)
            );

            btnDelete.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, btnDelete.Width, btnDelete.Height, 15, 15)
            );

            btnClear.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, btnClear.Width, btnClear.Height, 15, 15)
            );

            btnSearch.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, btnSearch.Width, btnSearch.Height, 15, 15)
            );

            btnBack.Region = System.Drawing.Region.FromHrgn(
                CreateRoundRectRgn(0, 0, btnBack.Width, btnBack.Height, 15, 15)
            );
        }
        private void LoadCategories()
        {
            try
            {
                ProductService service = new ProductService();
                var categories = service.GetCategories();
                var filterCategories = categories.ToList();

                filterCategories.Insert(0, new BikeShop.Entities.ProductCategory
                {
                    ProductCategoryId = 0,
                    Name = "All Categories"
                });

                cboCategory.DisplayMember = "Name";
                cboCategory.ValueMember = "ProductCategoryId";
                cboCategory.DataSource = filterCategories;
                cboCategory.SelectedIndex = -1;
                cboCategory2.DisplayMember = "Name";
                cboCategory2.ValueMember = "ProductCategoryId";
                cboCategory2.DataSource = categories.ToList();
                cboCategory2.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        private void LoadProducts()
        {
            try
            {
                ProductService service = new ProductService();
                int? categoryId = cboCategory.SelectedValue is int id
                    ? id
                    : null;

                var products = service.GetProducts(txtSearch.Text, categoryId);
                dgvInventory.AutoGenerateColumns = false;
                dgvInventory.DataSource = products;
                dgvInventory.ClearSelection();
                dgvInventory.CurrentCell = null;
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        private bool validateData()
        {
            ProductService service = new ProductService();

            if (!service.IsValidProductName(txtProductName.Text))
            {
                MessageBox.Show("Please enter a product name.");
                txtProductName.Focus();
                return false;
            }

            if (!service.IsValidProductNumber(txtProductNumber.Text))
            {
                MessageBox.Show("Please enter a product number.");
                txtProductNumber.Focus();
                return false;
            }

            int? categoryId = cboCategory2.SelectedValue is int id
                ? id
                : null;

            if (!service.IsValidCategory(categoryId))
            {
                MessageBox.Show("Please select a product category.");
                cboCategory2.Focus();
                return false;
            }

            if (!decimal.TryParse(txtStandardCost.Text, out decimal cost)
                || !service.IsValidStandardCost(cost))
            {
                MessageBox.Show("Please enter a valid standard cost.");
                txtStandardCost.Focus();
                return false;
            }

            if (!decimal.TryParse(txtListPrice.Text, out decimal price)
                || !service.IsValidListPrice(price))
            {
                MessageBox.Show("Please enter a valid list price.");
                txtListPrice.Focus();
                return false;
            }

            return true;
        }

        private void ClearDetails()
        {
            selectedProductId = null;
            txtProductName.Clear();
            txtProductNumber.Clear();
            txtStandardCost.Clear();
            txtListPrice.Clear();
            txtColor.Clear();
            txtSize.Clear();
            cboCategory2.SelectedIndex = -1;
            dgvInventory.ClearSelection();
            dgvInventory.CurrentCell = null;
        }
        private void frmProductMaintenance_Load(object sender, EventArgs e)
        {
            LoadCategories();
            LoadProducts();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!validateData())
            {
                return;
            }

            try
            {
                var product = new BikeShop.Entities.Product

                {
                    Name = txtProductName.Text.Trim(),
                    ProductNumber = txtProductNumber.Text.Trim(),
                    ProductCategoryId = (int)cboCategory2.SelectedValue,
                    StandardCost = decimal.Parse(txtStandardCost.Text),
                    ListPrice = decimal.Parse(txtListPrice.Text),
                    Color = string.IsNullOrWhiteSpace(txtColor.Text) ? null : txtColor.Text.Trim(),
                    Size = string.IsNullOrWhiteSpace(txtSize.Text) ? null : txtSize.Text.Trim(),
                };

                ProductService service = new ProductService();
                service.AddProduct(product);
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                MessageBox.Show(ex.GetBaseException().Message);
                return;
            }
            MessageBox.Show("Product added successfully.");
            LoadProducts();
            ClearDetails();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedProductId == null)
            {
                MessageBox.Show("Please select a product.");
                return;
            }

            if (!validateData())
            {
                return;
            }
            try
            {
                var product = new BikeShop.Entities.Product
                {
                    ProductId = selectedProductId.Value,
                    Name = txtProductName.Text.Trim(),
                    ProductNumber = txtProductNumber.Text.Trim(),
                    ProductCategoryId = (int)cboCategory2.SelectedValue,
                    StandardCost = decimal.Parse(txtStandardCost.Text),
                    ListPrice = decimal.Parse(txtListPrice.Text),
                    Color = string.IsNullOrWhiteSpace(txtColor.Text) ? null : txtColor.Text.Trim(),
                    Size = string.IsNullOrWhiteSpace(txtSize.Text) ? null : txtSize.Text.Trim()
                };

                ProductService service = new ProductService();

                if (!service.UpdateProduct(product))
                {
                    MessageBox.Show("Product not found.");
                    return;
                }
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                MessageBox.Show(ex.GetBaseException().Message);
                return;
            }
            MessageBox.Show("Product updated successfully.");
            LoadProducts();
            ClearDetails();

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProductId == null)
            {
                MessageBox.Show("Please select a product.");
                return;
            }

            try
            {
                ProductService service = new ProductService();
                var product = service.GetProduct(selectedProductId.Value);

                if (product == null)
                {
                    MessageBox.Show("Product not found.");
                    return;
                }

                if (!service.CanDeleteProduct(product.ProductId))
                {
                    MessageBox.Show("Cannot delete a product associated with existing sales.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to delete {product.Name}?",
                    "Confirm Deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                {
                    return;
                }

                if (!service.DeleteProduct(product.ProductId))
                {
                    MessageBox.Show("Product could not be deleted.");
                    return;
                }
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                MessageBox.Show(ex.GetBaseException().Message);
                return;
            }
            MessageBox.Show("Product deleted successfully.");
            LoadProducts();
            ClearDetails();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvInventory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblBikeDetails_Click(object sender, EventArgs e)
        {

        }

        private void dgvInventory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                int productId = Convert.ToInt32(dgvInventory.Rows[e.RowIndex].Cells["colProductID"].Value);
                ProductService service = new ProductService();
                var product = service.GetProduct(productId);

                if (product == null)
                {
                    return;
                }
                selectedProductId = product.ProductId;
                txtProductName.Text = product.Name;
                txtProductNumber.Text = product.ProductNumber;
                txtStandardCost.Text = product.StandardCost.ToString("F2");
                txtListPrice.Text = product.ListPrice.ToString("F2");
                txtColor.Text = product.Color ?? "";
                txtSize.Text = product.Size ?? "";

                if (product.ProductCategoryId.HasValue)
                {
                    cboCategory2.SelectedValue = product.ProductCategoryId.Value;
                }
                else
                {
                    cboCategory2.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                ErrorLogger.Log(ex);
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearDetails();
        }

        private void txtListPrice_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
