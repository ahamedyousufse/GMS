using GreenLifeManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace GreenLifeManagementSystem.DataAccess
{
    public class CustomerRepository
    {
        public bool RegisterCustomer(Customer customer)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "INSERT INTO Customer (FullName, Email, Password, Phone, Address) " +
                               "VALUES (@FullName, @Email, @Password, @Phone, @Address)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FullName", customer.FullName);
                    cmd.Parameters.AddWithValue("@Email", customer.Email);
                    cmd.Parameters.AddWithValue("@Password", customer.Password);
                    cmd.Parameters.AddWithValue("@Phone", customer.Phone ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Address", customer.Address ?? (object)DBNull.Value);

                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
            }
        }

        public Customer GetCustomerByEmail(string email)
        {
            Customer customer = null;

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT * FROM Customer WHERE Email=@Email";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            customer = new Customer
                            {
                                CustomerID = (int)reader["CustomerID"],
                                FullName = reader["FullName"].ToString(),
                                Email = reader["Email"].ToString(),
                                Password = reader["Password"].ToString(),
                                Phone = reader["Phone"].ToString(),
                                Address = reader["Address"].ToString()
                            };
                        }
                    }
                }
            }

            return customer;
        }

        public List<Customer> GetAllCustomers()
        {
            List<Customer> customers = new List<Customer>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT * FROM Customer";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Customer customer = new Customer
                            {
                                CustomerID = (int)reader["CustomerID"],
                                FullName = reader["FullName"].ToString(),
                                Email = reader["Email"].ToString(),
                                Password = reader["Password"].ToString(),
                                Phone = reader["Phone"].ToString(),
                                Address = reader["Address"].ToString()
                            };

                            customers.Add(customer);
                        }
                    }
                }
            }

            return customers;
        }

        public bool UpdateCustomer(int customerID, string fullName, string email, string phone, string address)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"UPDATE Customer
                         SET FullName = @FullName,
                             Email = @Email,
                             Phone = @Phone,
                             Address = @Address
                         WHERE CustomerID = @CustomerID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@FullName", fullName);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Phone", phone);
                cmd.Parameters.AddWithValue("@Address", address);
                cmd.Parameters.AddWithValue("@CustomerID", customerID);

                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }

        public bool UpdateCustomerProfile(Customer customer, out string errorMessage)
        {
            errorMessage = "";
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = @"UPDATE Customer 
                             SET FullName=@FullName, Phone=@Phone, Address=@Address, Password=@Password
                             WHERE CustomerID=@CustomerID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@FullName", customer.FullName);
                        cmd.Parameters.AddWithValue("@Phone", customer.Phone);
                        cmd.Parameters.AddWithValue("@Address", customer.Address);
                        cmd.Parameters.AddWithValue("@Password", customer.Password);
                        cmd.Parameters.AddWithValue("@CustomerID", customer.CustomerID);

                        int rows = cmd.ExecuteNonQuery();
                        return rows > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Database error: " + ex.Message;
                return false;
            }
        }

        public Customer GetCustomerByID(int customerID)
        {
            Customer customer = null;

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT * FROM Customer WHERE CustomerID = @CustomerID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            customer = new Customer
                            {
                                CustomerID = (int)reader["CustomerID"],
                                FullName = reader["FullName"].ToString(),
                                Email = reader["Email"].ToString(),
                                Password = reader["Password"].ToString(),
                                Phone = reader["Phone"].ToString(),
                                Address = reader["Address"].ToString()
                            };
                        }
                    }
                }
            }

            return customer;
        }
    }
}
