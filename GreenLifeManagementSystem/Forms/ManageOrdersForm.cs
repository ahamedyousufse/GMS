using GreenLifeManagementSystem.DataAccess;
using System;
using System.IO;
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
    public partial class ManageOrdersForm : Form
    {
        private OrderRepository orderRepository = new OrderRepository();

        public ManageOrdersForm()
        {
            InitializeComponent();
        }

        private void LoadOrders()
        {
            dgvOrders.DataSource = null;
            dgvOrders.DataSource = orderRepository.GetAllOrders();
        }

        private void ManageOrdersForm_Load(object sender, EventArgs e)
        {
            cmbStatus.Items.Add("Pending");
            cmbStatus.Items.Add("Processing");
            cmbStatus.Items.Add("Shipped");
            cmbStatus.Items.Add("Delivered");
            cmbStatus.Items.Add("Cancelled");

            cmbStatus.SelectedIndex = 0;

            LoadOrders();
        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an order.");
                return;
            }

            int orderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["OrderID"].Value);
            string newStatus = cmbStatus.SelectedItem.ToString();

            OrderRepository repo = new OrderRepository();

            bool success = repo.UpdateOrderStatus(orderId, newStatus);

            if (success)
                MessageBox.Show("Order status updated successfully!");
            else
                MessageBox.Show("Failed to update order status.");

            LoadOrders();
        }

        private void btnExportCSV_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV files (*.csv)|*.csv";
            sfd.FileName = "OrderHistory.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();

                // Column Headers
                foreach (DataGridViewColumn col in dgvOrders.Columns)
                {
                    sb.Append(col.HeaderText + ",");
                }
                sb.AppendLine();

                // Rows
                foreach (DataGridViewRow row in dgvOrders.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            sb.Append(cell.Value?.ToString() + ",");
                        }
                        sb.AppendLine();
                    }
                }

                File.WriteAllText(sfd.FileName, sb.ToString());
                MessageBox.Show("Order history exported successfully!");
            }
        }
    }
}
