using System;
using System.Data.SqlClient;
using GreenLifeManagementSystem.Models;

namespace GreenLifeManagementSystem.DataAccess
{
    public class AdminRepository
    {
        public Admin GetAdminByUsername(string username)
        {
            Admin admin = null;

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT * FROM Admin WHERE Username=@username";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            admin = new Admin
                            {
                                AdminID = (int)reader["AdminID"],
                                Username = reader["Username"].ToString(),
                                Password = reader["Password"].ToString()
                            };
                        }
                    }
                }
            }

            return admin;
        }
    }
}
