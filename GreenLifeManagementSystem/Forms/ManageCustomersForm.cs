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
    public partial class ManageCustomersForm : Form
    {
        public ManageCustomersForm()
        {
            InitializeComponent();
        }

        CustomerRepository repo = new CustomerRepository();

        private void ManageCustomersForm_Load(object sender, EventArgs e)
        {
            dgvCustomers.DataSource = repo.GetAllCustomers();
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count > 0)
            {
                txtFullName.Text = dgvCustomers.SelectedRows[0].Cells["FullName"].Value.ToString();
                txtEmail.Text = dgvCustomers.SelectedRows[0].Cells["Email"].Value.ToString();
                txtPhone.Text = dgvCustomers.SelectedRows[0].Cells["Phone"].Value.ToString();
                txtAddress.Text = dgvCustomers.SelectedRows[0].Cells["Address"].Value.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a customer.");
                return;
            }

            int customerID = Convert.ToInt32(
                dgvCustomers.SelectedRows[0].Cells["CustomerID"].Value
            );

            bool success = repo.UpdateCustomer(
                customerID,
                txtFullName.Text,
                txtEmail.Text,
                txtPhone.Text,
                txtAddress.Text
            );

            if (success)
                MessageBox.Show("Customer updated successfully!");
            else
                MessageBox.Show("Update failed.");

            dgvCustomers.DataSource = repo.GetAllCustomers();
        }
    }
}
