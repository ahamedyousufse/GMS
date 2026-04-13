using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using GreenLifeManagementSystem.Models;

namespace GreenLifeManagementSystem.DataAccess
{
    public class ReviewRepository
    {
        public void AddReview(Review review)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"INSERT INTO Review
                         (ProductID, CustomerID, Rating, Comment, ReviewDate)
                         VALUES
                         (@ProductID, @CustomerID, @Rating, @Comment, GETDATE())";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ProductID", review.ProductID);
                    cmd.Parameters.AddWithValue("@CustomerID", review.CustomerID);
                    cmd.Parameters.AddWithValue("@Rating", review.Rating);
                    cmd.Parameters.AddWithValue("@Comment", review.Comment);

                    //conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Review> GetReviewsByProduct(int productId)
        {
            List<Review> reviews = new List<Review>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Review WHERE ProductID = @ProductID", conn))
            {
                cmd.Parameters.AddWithValue("@ProductID", productId);

                //conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        reviews.Add(new Review
                        {
                            ReviewID = (int)reader["ReviewID"],
                            ProductID = (int)reader["ProductID"],
                            CustomerID = (int)reader["CustomerID"],
                            Rating = reader["Rating"] != DBNull.Value ? (int)reader["Rating"] : 0,
                            Comment = reader["Comment"]?.ToString(),
                            ReviewDate = reader["ReviewDate"] != DBNull.Value
                                         ? (DateTime)reader["ReviewDate"]
                                         : DateTime.Now
                        });
                    }
                }
            }

            return reviews;
        }

    }
}
