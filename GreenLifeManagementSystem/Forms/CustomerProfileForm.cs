using GreenLifeManagementSystem.DataAccess;
using GreenLifeManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GreenLifeManagementSystem.Forms
{
    public partial class CustomerProfileForm : Form
    {

        private int _customerID;
        private CustomerRepository customerRepo = new CustomerRepository();
        public CustomerProfileForm(int customerID)
        {
            InitializeComponent();
            _customerID = customerID;
        }

        private void LoadCustomerDetails()
        {
            CustomerRepository userRepository = new CustomerRepository();
            Customer customer = userRepository.GetCustomerByID(_customerID);

            if (customer != null)
            {
                txtFullName.Text = customer.FullName;
                txtEmail.Text = customer.Email;
                txtPhone.Text = customer.Phone;
                txtPassword.Text = customer.Password;
                txtAddress.Text = customer.Address;
            }
        }

        private void CustomerProfileForm_Load(object sender, EventArgs e)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            LoadCustomerDetails();

            sw.Stop();
            MessageBox.Show("Load Time: " + sw.ElapsedMilliseconds + " ms");
        }

        private void btnSaveProfile_Click(object sender, EventArgs e)
        {
            Customer updated = new Customer
            {
                CustomerID = _customerID,
                FullName = txtFullName.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                Password = txtPassword.Text // optional
            };

            bool success = customerRepo.UpdateCustomerProfile(updated, out string errorMessage);

            if (success)
            {
                MessageBox.Show("Profile updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
