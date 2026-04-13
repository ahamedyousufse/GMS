using GreenLifeManagementSystem.DataAccess;
using GreenLifeManagementSystem.Models;
using GreenLifeSystem.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GreenLifeManagementSystem.Forms
{
    public partial class ManageProductForm : Form
    {
        private ProductService productService = new ProductService();
        public ManageProductForm()
        {
            InitializeComponent();
        }

        private bool TryBuildProduct(out Product product, out string errorMessage)
        {
            product = null;
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                errorMessage = "Product name is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCategory.Text))
            {
                errorMessage = "Category is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSupplier.Text))
            {
                errorMessage = "Supplier is required.";
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                errorMessage = "Price must be a valid positive number.";
                return false;
            }

            if (!int.TryParse(txtQuantity.Text, out int stock) || stock < 0)
            {
                errorMessage = "Stock must be a valid positive whole number.";
                return false;
            }

            product = new Product
            {
                Name = txtName.Text.Trim(),
                Category = txtCategory.Text.Trim(),
                Supplier = txtSupplier.Text.Trim(),
                Price = price,
                Stock = stock
            };

            return true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!TryBuildProduct(out Product product, out string validationError))
            {
                MessageBox.Show(validationError,
                                "Invalid Input",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            try
            {
                productService.AddProduct(product);
                LoadProducts();
                ClearForm();

                MessageBox.Show("Product added successfully.",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            catch (SqlException)
            {
                MessageBox.Show("Unable to save product due to a database issue. Please check the server connection.",
                                "Database Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                MessageBox.Show("An unexpected error occurred. Please contact system support.",
                                "System Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            txtName.Clear();
            txtCategory.Clear();
            txtSupplier.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
        }
    
        private void CheckLowStock()
        {
            ProductRepository repo = new ProductRepository();
            var lowStockProducts = repo.GetLowStockProducts(5);

            if (lowStockProducts.Count > 0)
            {
                MessageBox.Show(
                    "Warning! Some products are low in stock.",
                    "Low Stock Alert",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                dgvLowStock.DataSource = lowStockProducts;
            } else
            {
                dgvLowStock.DataSource = null;
            }
        }




        //private void button1_Click(object sender, EventArgs e)
        //{
        //    Product product = new Product
        //    {
        //        Name = txtName.Text,
        //        Price = Convert.ToDecimal(txtPrice.Text),
        //        Stock = Convert.ToInt32(txtQuantity.Text),
        //        Category = txtCategory.Text,
        //        Supplier = txtSupplier.Text
        //    };

        //    productService.AddProduct(product);
        //    LoadProducts();
        //}

        private void HighlightLowStock()
        {
            int lowStockThreshold = 5;

            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                if (row.Cells["Stock"].Value != null)
                {
                    int stock = Convert.ToInt32(row.Cells["Stock"].Value);

                    if (stock <= lowStockThreshold)
                    {
                        row.DefaultCellStyle.BackColor = Color.Red;
                        row.DefaultCellStyle.ForeColor = Color.White;
                    }
                }
            }
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
            CheckLowStock();
            HighlightLowStock();
        }

        private void LoadProducts()
        {
            dgvProducts.DataSource = productService.GetAllProducts();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to delete the selected product?",
                            "Confirm Deletion",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question) == DialogResult.No)
            {
                return; // user cancelled deletion
            }
            if (dgvProducts.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["ProductId"].Value);
                productService.DeleteProduct(id);
                LoadProducts();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to update.",
                                "No Selection",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            if (!TryBuildProduct(out Product product, out string validationError))
            {
                MessageBox.Show(validationError,
                                "Invalid Input",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            try
            {
                product.ProductID = Convert.ToInt32(
                    dgvProducts.SelectedRows[0].Cells["ProductID"].Value);

                productService.UpdateProduct(product);
                LoadProducts();
                ClearForm();

                MessageBox.Show("Product updated successfully.",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            catch (SqlException)
            {
                MessageBox.Show("Database error occurred while updating the product.",
                                "Database Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                                "System Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
            CheckLowStock();
            HighlightLowStock();
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;  // ignore header row

            // Get the product object from the row
            Product product = dgvProducts.Rows[e.RowIndex].DataBoundItem as Product;

            if (product == null) return;  // safety check

            // Put product info into textboxes
            
            txtName.Text = product.Name;
            txtCategory.Text = product.Category;
            txtSupplier.Text = product.Supplier;
            txtPrice.Text = product.Price.ToString();
            txtQuantity.Text = product.Stock.ToString();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Text = "";
            txtCategory.Text = "";
            txtSupplier.Text = "";
            txtPrice.Text = "";
            txtQuantity.Text = "";
        }
    }
}
