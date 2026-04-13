using GreenLifeManagementSystem.DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GreenLifeManagementSystem.Forms
{
    public partial class MainDashboard : Form
    {
        public MainDashboard()
        {
            InitializeComponent();
        }

        private ProductRepository productRepo = new ProductRepository();
        private OrderRepository orderRepo = new OrderRepository();

        private void btnProducts_Click(object sender, EventArgs e)
        {
            var openForm = Application.OpenForms
                          .OfType<ManageProductForm>()
                          .FirstOrDefault();

            if (openForm == null)
            {
                ManageProductForm form = new ManageProductForm();
                form.Show();
            }
            else
            {
                openForm.BringToFront();
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
            AdminLoginForm loginForm = new AdminLoginForm();
            loginForm.Show();
        }

        private void btnManageOrders_Click(object sender, EventArgs e)
        {
            var openForm = Application.OpenForms
                          .OfType<ManageOrdersForm>()
                          .FirstOrDefault();

            if (openForm == null)
            {
                ManageOrdersForm form = new ManageOrdersForm();
                form.Show();
            }
            else
            {
                openForm.BringToFront();
            }
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            var openForm = Application.OpenForms
                          .OfType<ManageCustomersForm>()
                          .FirstOrDefault();

            if (openForm == null)
            {
                ManageCustomersForm form = new ManageCustomersForm();
                form.Show();
            }
            else
            {
                openForm.BringToFront();
            }
        }

        private void LoadDashboardStats()
        {
            try
            {
                lblTotalProducts.Text = "Products in Stock: " + productRepo.GetTotalProductsInStock();
                lblTotalSales.Text = "Total Sales: " + orderRepo.GetTotalSales().ToString("C");
                lblActiveOrders.Text = "Active Orders: " + orderRepo.GetActiveOrdersCount();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard stats: " + ex.Message,
                                "Dashboard Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void MainDashboard_Load(object sender, EventArgs e)
        {
            LoadDashboardStats();
        }

        private void btnManageReports_Click(object sender, EventArgs e)
        {
            var openForm = Application.OpenForms
                          .OfType<ManageReportsForm>()
                          .FirstOrDefault();

            if (openForm == null)
            {
                ManageReportsForm form = new ManageReportsForm();
                form.Show();
            }
            else
            {
                openForm.BringToFront();
            }
        }
    }
}
