using GreenLifeManagementSystem.DataAccess;
using GreenLifeManagementSystem.Models;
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
    public partial class CustomerOrdersForm : Form
    {
        private readonly int _customerID;
        private OrderRepository orderRepository = new OrderRepository();

        public CustomerOrdersForm(int customerID)
        {
            InitializeComponent();
            _customerID = customerID;
        }

        private void LoadOrders()
        {
            try
            {
                List<Order> orders = orderRepository.GetOrdersByCustomer(_customerID);

                //MessageBox.Show("Orders found: " + orders.Count);

                dgvOrders.DataSource = null;
                dgvOrders.DataSource = orders;

                if (dgvOrders.Columns["CustomerID"] != null)
                    dgvOrders.Columns["CustomerID"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading orders: " + ex.Message);
            }
        }


        private void CustomerOrdersForm_Load_1(object sender, EventArgs e)
        {
            //MessageBox.Show("Customer ID loading orders for: " + _customerID);
            LoadOrders();
        }
    }
}
