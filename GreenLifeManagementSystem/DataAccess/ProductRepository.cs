using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using GreenLifeManagementSystem.Models;

namespace GreenLifeManagementSystem.DataAccess
{
    public class ProductRepository
    {
        private const int LowStockThreshold = 5;
        public bool AddProduct(Product product)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "INSERT INTO Product (Name, Category, Price, Stock, Supplier, Discount) " +
                               "VALUES (@Name, @Category, @Price, @Stock, @Supplier, @Discount)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", product.Name);
                    cmd.Parameters.AddWithValue("@Category", product.Category);
                    cmd.Parameters.AddWithValue("@Price", product.Price);
                    cmd.Parameters.AddWithValue("@Stock", product.Stock);
                    cmd.Parameters.AddWithValue("@Supplier", product.Supplier ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Discount", product.Discount);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public List<Product> GetAllProducts()
        {
            List<Product> products = new List<Product>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT * FROM Product";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products.Add(new Product
                            {
                                // ProductID is changed to ProductId
                                ProductID = (int)reader["ProductId"],
                                Name = reader["Name"].ToString(),
                                Category = reader["Category"].ToString(),
                                Price = (decimal)reader["Price"],
                                Stock = (int)reader["Stock"],
                                Supplier = reader["Supplier"].ToString(),
                                Discount = (decimal)reader["Discount"]
                            });
                        }
                    }
                }
            }

            return products;
        }

        public int GetTotalProductsInStock()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT SUM(Stock) FROM Product";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    object result = cmd.ExecuteScalar();
                    return result != DBNull.Value ? Convert.ToInt32(result) : 0;
                }
            }
        }

        public List<Product> GetStockReport()
        {
            List<Product> products = new List<Product>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT ProductID, Name, Category, Stock, Supplier, Price, Discount FROM Product";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(new Product
                        {
                            ProductID = (int)reader["ProductID"],
                            Name = reader["Name"].ToString(),
                            Category = reader["Category"].ToString(),
                            Stock = (int)reader["Stock"],
                            Supplier = reader["Supplier"].ToString(),
                            Price = (decimal)reader["Price"],
                            Discount = (decimal)reader["Discount"]
                        });
                    }
                }
            }

            return products;
        }

        public List<Product> GetLowStockProducts(int threshold)
        {
            List<Product> products = new List<Product>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Product WHERE Stock <= @Threshold", conn))
            {
                cmd.Parameters.AddWithValue("@Threshold", threshold);

                //conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(new Product
                        {
                            ProductID = (int)reader["ProductID"],
                            Name = reader["Name"].ToString(),
                            Price = (decimal)reader["Price"],
                            Stock = (int)reader["Stock"],
                            Supplier = reader["Supplier"].ToString(),
                            Discount = (decimal)reader["Discount"],
                            Category = reader["Category"].ToString(),
                        });
                    }
                }
            }

            return products;
        }



        // You can add UpdateProduct and DeleteProduct similarly

    }
}
