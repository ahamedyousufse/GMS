using GreenLifeManagementSystem.DataAccess;
using GreenLifeManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq.Expressions;
using System.Windows.Forms;

namespace GreenLifeSystem.Services
{
    public class ProductService
    {
        public List<Product> GetAllProducts()
        {
            List<Product> products = new List<Product>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                //conn.Open();
                string query = "SELECT * FROM Product";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    products.Add(new Product
                    {
                        ProductID = Convert.ToInt32(reader["ProductId"]),
                        Name = reader["Name"].ToString(),
                        Price = Convert.ToDecimal(reader["Price"]),
                        Stock = Convert.ToInt32(reader["Stock"]),
                        Category = reader["Category"].ToString(),
                        Supplier = reader["Supplier"].ToString(),
                        Discount = Convert.ToDecimal(reader["Discount"])    
                    });
                }
            }

            return products;
        }

        public void AddProduct(Product product)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                //conn.Open();
                string query = "INSERT INTO Product (Name, Price, Stock, Category, Supplier) VALUES (@Name, @Price, @Stock, @Category, @Supplier)";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Name", product.Name);
                cmd.Parameters.AddWithValue("@Price", product.Price);
                cmd.Parameters.AddWithValue("@Stock", product.Stock);
                cmd.Parameters.AddWithValue("@Category", product.Category);
                cmd.Parameters.AddWithValue("@Supplier", product.Supplier);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteProduct(int id)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                //conn.Open();
                string query = "DELETE FROM Product WHERE ProductId=@Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }

           
        }

        public void UpdateProduct(Product product)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                //conn.Open();

                string query = @"UPDATE Product 
                         SET Name = @Name,
                             Category = @Category,
                             Price = @Price,
                             Stock = @Stock,
                             Supplier = @Supplier,
                             Discount = @Discount
                         WHERE ProductId = @ProductId";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", product.Name);
                    cmd.Parameters.AddWithValue("@Category", product.Category);
                    cmd.Parameters.AddWithValue("@Price", product.Price);
                    cmd.Parameters.AddWithValue("@Stock", product.Stock);
                    cmd.Parameters.AddWithValue("@Supplier", product.Supplier);
                    cmd.Parameters.AddWithValue("@Discount", product.Discount);
                    cmd.Parameters.AddWithValue("@ProductId", product.ProductID);

                    cmd.ExecuteNonQuery();
                }
            }
        }



    }
}
