using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using GreenLifeManagementSystem.DataAccess;

namespace GreenLifeManagementSystem.Forms
{
    public partial class CustomerRegisterForm : Form
    {
        public CustomerRegisterForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string address = txtAddress.Text.Trim();

            if (string.IsNullOrEmpty(fullName) ||
                string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please fill all required fields.");
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    //conn.Open();

                    // Check if email already exists
                    string checkQuery = "SELECT COUNT(*) FROM Customer WHERE Email = @Email";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@Email", email);

                    int existing = (int)checkCmd.ExecuteScalar();

                    if (existing > 0)
                    {
                        MessageBox.Show("Email already registered.");
                        return;
                    }

                    // Insert new customer
                    string insertQuery = @"
                INSERT INTO Customer (FullName, Email, Password, Phone, Address)
                VALUES (@FullName, @Email, @Password, @Phone, @Address)";

                    SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                    insertCmd.Parameters.AddWithValue("@FullName", fullName);
                    insertCmd.Parameters.AddWithValue("@Email", email);
                    insertCmd.Parameters.AddWithValue("@Password", password);
                    insertCmd.Parameters.AddWithValue("@Phone", phone);
                    insertCmd.Parameters.AddWithValue("@Address", address);

                    insertCmd.ExecuteNonQuery();

                    MessageBox.Show("Registration successful!");

                    CustomerLoginForm loginForm = new CustomerLoginForm();
                    loginForm.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            CustomerLoginForm loginForm = new CustomerLoginForm();
            loginForm.Show();
            this.Hide();
        }
    }
}
