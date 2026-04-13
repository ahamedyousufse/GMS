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
    public partial class ManageReportsForm : Form
    {
        public ManageReportsForm()
        {
            InitializeComponent();
        }

        private OrderRepository orderRepo = new OrderRepository();
        private ProductRepository productRepo = new ProductRepository();


        private void ManageReportsForm_Load(object sender, EventArgs e)
        {
            dgvSalesReport.DataSource = orderRepo.GetSalesReport();
            dgvStockReport.DataSource = productRepo.GetStockReport();

            // Fill Customer ComboBox for Customer Orders
            var customers = new CustomerRepository().GetAllCustomers();
            comboCustomers.DataSource = customers;
            comboCustomers.DisplayMember = "FullName";
            comboCustomers.ValueMember = "CustomerID";

            // Automatically load first customer's orders
            if (comboCustomers.Items.Count > 0)
            {
                int firstCustomerID = (int)comboCustomers.SelectedValue;
                LoadCustomerOrders(firstCustomerID);
            }
        }

        private void LoadCustomerOrders(int customerID)
        {
            var orders = orderRepo.GetCustomerOrderHistory(customerID);
            dgvCustomerOrders.DataSource = null;
            dgvCustomerOrders.DataSource = orders;
        }

        private void comboCustomers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboCustomers.SelectedValue != null && int.TryParse(comboCustomers.SelectedValue.ToString(), out int customerID))
            {
                LoadCustomerOrders(customerID);
            }
        }
    }
}
