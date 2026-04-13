using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GreenLifeManagementSystem.DataAccess
{
    public static class DatabaseHelper
    {
        private static readonly string connectionString = @"Server=DESKTOP-4HVRMB6\SQLEXPRESS;Database=GreenLifeDB;Trusted_Connection=True;";

        public static SqlConnection GetConnection()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
            }
            catch (Exception ex)
            {
                //throw new Exception("Database connection failed: " + ex.Message);
                MessageBox.Show(
        "Cannot connect to the database. Please make sure the SQL Server is running.",
        "Database Connection Error",
        MessageBoxButtons.OK,
        MessageBoxIcon.Error
    );
            }
            return conn;
        }
    }
}
