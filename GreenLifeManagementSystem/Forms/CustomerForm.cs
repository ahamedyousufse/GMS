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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Menu;

namespace GreenLifeManagementSystem.Forms
{
    public partial class CustomerForm : Form
    {

        private readonly int _customerID;
        private readonly string _connectionString;

        public CustomerForm(int customerID)
        {
            InitializeComponent();
            _customerID = customerID;
        }

        public CustomerForm(int customerID, string connectionString)
        {
            InitializeComponent();
            _customerID = customerID;
            _connectionString = connectionString;
        }


        private ProductService productService = new ProductService();

        private void CustomerForm_Load_1(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                var products = productService.GetAllProducts();
                dgvProductsCustomer.DataSource = null;
                dgvProductsCustomer.DataSource = products;

                dgvProductsCustomer.Columns["ProductID"].Visible = false; // hide internal ID
                dgvProductsCustomer.Columns["Supplier"].Visible = false;  // optional
            }
            catch (SqlException)
            {
                MessageBox.Show("Database error while loading products.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim().ToLower();

            var filtered = productService.GetAllProducts()
                .Where(p => (!string.IsNullOrEmpty(p.Name) && p.Name.ToLower().Contains(keyword)) ||
                            (!string.IsNullOrEmpty(p.Category) && p.Category.ToLower().Contains(keyword)))
                .ToList();

            dgvProductsCustomer.DataSource = null;
            dgvProductsCustomer.DataSource = filtered;
        }

        private List<CartItem> cart = new List<CartItem>();

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (dgvProductsCustomer.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedProduct = dgvProductsCustomer.SelectedRows[0].DataBoundItem as Product;

            if (selectedProduct == null)
            {
                MessageBox.Show("Unable to retrieve selected product.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int quantity = (int)nudQuantity.Value;

            if (quantity <= 0)
            {
                MessageBox.Show("Quantity must be greater than 0.", "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (quantity > selectedProduct.Stock)
            {
                MessageBox.Show("Product is not available at the moment!", "sold out", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if already in cart
            var existing = cart.FirstOrDefault(c => c.ProductID == selectedProduct.ProductID);
            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductID = selectedProduct.ProductID,
                    ProductName = selectedProduct.Name,
                    UnitPrice = selectedProduct.Price,
                    Quantity = quantity,
                    Discount = selectedProduct.Discount
                });
            }

            MessageBox.Show($"Added {quantity} x {selectedProduct.Name} to cart.", "Added to Cart", MessageBoxButtons.OK, MessageBoxIcon.Information);

            RefreshCartGrid();
            UpdateTotal();
        }

        private void RefreshCartGrid()
        {
            dgvCart.DataSource = null;
            dgvCart.DataSource = cart;

            dgvCart.Columns["ProductID"].Visible = false; // hide internal ID
        }

        private void btnRemoveFromCart_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an item to remove.");
                return;
            }

            var selectedItem = dgvCart.SelectedRows[0].DataBoundItem as CartItem;

            cart.Remove(selectedItem);
            RefreshCartGrid();
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            decimal total = cart.Sum(c => c.SubTotal);
            lblTotal.Text = "Total: " + total.ToString("C");
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("Cart is empty.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal totalAmount = 0;
            if (!string.IsNullOrEmpty(lblTotal.Text))
            {
                string text = lblTotal.Text.Replace("Total: ", "").Replace("£", "").Trim();
                totalAmount = Convert.ToDecimal(text);
            }

            OrderRepository orderRepo = new OrderRepository();

            bool success = orderRepo.PlaceOrder(_customerID, cart, totalAmount, out string errorMessage);

            if (success)
            {
                MessageBox.Show("Order placed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cart.Clear();
                RefreshCartGrid();
                UpdateTotal();
                LoadProducts();
            }
            else
            {
                MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //MessageBox.Show("Customer ID placing order: " + _customerID);

        }
        private void btnTrackOrders_Click(object sender, EventArgs e)
        {
            var openForm = Application.OpenForms
                          .OfType<CustomerOrdersForm>()
                          .FirstOrDefault();

            if (openForm == null)
            {
                CustomerOrdersForm form = new CustomerOrdersForm(_customerID);
                form.Show();
            }
            else
            {
                openForm.BringToFront();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var openForm = Application.OpenForms
                          .OfType<CustomerProfileForm>()
                          .FirstOrDefault();

            if (openForm == null)
            {
                CustomerProfileForm form = new CustomerProfileForm(_customerID);
                form.Show();
            }
            else
            {
                openForm.BringToFront();
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            UserPortal userPortal = new UserPortal();
            userPortal.Show();
            this.Hide();
        }

        private void btnWriteReview_Click(object sender, EventArgs e)
        {
            if (dgvProductsCustomer.SelectedRows.Count > 0)
            {
                int productID = Convert.ToInt32(dgvProductsCustomer.SelectedRows[0].Cells["ProductID"].Value);

                AddReviewForm form = new AddReviewForm(productID, _customerID, _connectionString);
                form.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please select a product first.");
            }
        }

        private void LoadReviews(int productId)
        {
            var reviews = _reviewRepo.GetReviewsByProduct(productId);

            if (reviews.Count == 0)
            {
                dgvReviews.DataSource = null;
                lblReviews.Text = "No reviews for this product yet.";
            }
            else
            {
                lblReviews.Text = "Product Reviews";
            }

            dgvReviews.DataSource = null;
            dgvReviews.DataSource = reviews;

            // Hide unnecessary columns
            if (dgvReviews.Columns.Contains("ReviewID"))
                dgvReviews.Columns["ReviewID"].Visible = false;

            if (dgvReviews.Columns.Contains("ProductID"))
                dgvReviews.Columns["ProductID"].Visible = false;

            if (dgvReviews.Columns.Contains("CustomerID"))
                dgvReviews.Columns["CustomerID"].Visible = false;

            // Optional formatting
            if (dgvReviews.Columns.Contains("ReviewDate"))
                dgvReviews.Columns["ReviewDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }


        private ReviewRepository _reviewRepo = new ReviewRepository();

        private void dgvProductsCustomer_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProductsCustomer.SelectedRows.Count == 0)
                return;

            var selectedProduct = dgvProductsCustomer.SelectedRows[0].DataBoundItem as Product;
            if (selectedProduct == null)
                return;

            LoadReviews(selectedProduct.ProductID);
        }
    }

}
