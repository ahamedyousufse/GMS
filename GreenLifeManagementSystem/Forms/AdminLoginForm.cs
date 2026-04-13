using System;
using System.Windows.Forms;
using GreenLifeManagementSystem.DataAccess;
using GreenLifeManagementSystem.Models;

namespace GreenLifeManagementSystem.Forms
{
    public partial class AdminLoginForm : Form
    {
        // if anything goes wrong, remove the "readonly" below!
        private readonly AdminRepository adminRepo;

        public AdminLoginForm()
        {
            InitializeComponent();
            this.AcceptButton = btnLogin;
            adminRepo = new AdminRepository();
        }

        private void btnExit_Click_1(object sender, EventArgs e)
        {
            //Application.Exit();
            UserPortal userPortal = new UserPortal();
            userPortal.Show();
            this.Hide();
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "Please enter both username and password.";
                return;
            }

            try
            {
                Admin admin = adminRepo.GetAdminByUsername(username);

                if (admin != null && admin.Password == password)
                {
                    // Login successful
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    lblMessage.Text = "Login successful!";
                    // Open Admin Dashboard
                    MainDashboard dashboard = new MainDashboard();
                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Text = "Invalid username or password.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void AdminLoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
