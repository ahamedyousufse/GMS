using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using GreenLifeManagementSystem.Models;

namespace GreenLifeManagementSystem.DataAccess
{
    public class OrderRepository
    {
        public int CreateOrder(Order order)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "INSERT INTO Orders (CustomerID, TotalAmount, Status) " +
                               "OUTPUT INSERTED.OrderID " +
                               "VALUES (@CustomerID, @TotalAmount, @Status)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", order.CustomerID);
                    cmd.Parameters.AddWithValue("@TotalAmount", order.TotalAmount);
                    cmd.Parameters.AddWithValue("@Status", order.Status);

                    return (int)cmd.ExecuteScalar(); // returns new OrderID
                }
            }
        }

        public List<Order> GetOrdersByCustomer(int customerID)
        {
            List<Order> orders = new List<Order>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT OrderID, CustomerID, OrderDate, TotalAmount, Status
                         FROM Orders
                         WHERE CustomerID = @CustomerID
                         ORDER BY OrderDate DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CustomerID", customerID);

                //conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    orders.Add(new Order
                    {
                        OrderID = Convert.ToInt32(reader["OrderID"]),
                        CustomerID = Convert.ToInt32(reader["CustomerID"]),
                        OrderDate = Convert.ToDateTime(reader["OrderDate"]),
                        TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                        Status = reader["Status"].ToString()
                    });
                }
            }

            return orders;
        }


        public bool PlaceOrder(int customerID, List<CartItem> cart, decimal totalAmount, out string errorMessage)
        {
            errorMessage = "";

            if (cart.Count == 0)
            {
                errorMessage = "Cart is empty.";
                return false;
            }

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    //conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // 1️⃣ Insert into Orders
                            string insertOrder = @"
                                INSERT INTO [Orders] (CustomerID, OrderDate, TotalAmount, Status)
                                OUTPUT INSERTED.OrderID
                                VALUES (@CustomerID, @OrderDate, @TotalAmount, @Status)";

                            SqlCommand orderCmd = new SqlCommand(insertOrder, conn, transaction);
                            orderCmd.Parameters.AddWithValue("@CustomerID", customerID);
                            orderCmd.Parameters.AddWithValue("@OrderDate", DateTime.Now);
                            orderCmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                            orderCmd.Parameters.AddWithValue("@Status", "Pending");

                            int orderID = (int)orderCmd.ExecuteScalar();

                            // 2️⃣ Insert each cart item into OrderDetails and reduce stock
                            foreach (var item in cart)
                            {
                                string insertDetail = @"
                                    INSERT INTO OrderDetails (OrderID, ProductID, Quantity, UnitPrice)
                                    VALUES (@OrderID, @ProductID, @Quantity, @UnitPrice)";

                                SqlCommand detailCmd = new SqlCommand(insertDetail, conn, transaction);
                                detailCmd.Parameters.AddWithValue("@OrderID", orderID);
                                detailCmd.Parameters.AddWithValue("@ProductID", item.ProductID);
                                detailCmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                                detailCmd.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                                detailCmd.ExecuteNonQuery();

                                // Reduce stock
                                string updateStock = "UPDATE Product SET Stock = Stock - @Quantity WHERE ProductID = @ProductID";
                                SqlCommand stockCmd = new SqlCommand(updateStock, conn, transaction);
                                stockCmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                                stockCmd.Parameters.AddWithValue("@ProductID", item.ProductID);
                                stockCmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            return true;
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            errorMessage = "Database error: " + ex.Message;
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Connection error: " + ex.Message;
                return false;
            }
        }

        public List<Order> GetAllOrders()
        {
            List<Order> orders = new List<Order>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT OrderID, CustomerID, OrderDate, TotalAmount, Status
                         FROM Orders
                         ORDER BY OrderDate DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    orders.Add(new Order
                    {
                        OrderID = Convert.ToInt32(reader["OrderID"]),
                        CustomerID = Convert.ToInt32(reader["CustomerID"]),
                        OrderDate = Convert.ToDateTime(reader["OrderDate"]),
                        TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                        Status = reader["Status"].ToString()
                    });
                }
            }

            return orders;
        }

        public bool UpdateOrderStatus(int orderID, string newStatus)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "UPDATE Orders SET Status = @Status WHERE OrderID = @OrderID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Status", newStatus);
                cmd.Parameters.AddWithValue("@OrderID", orderID);

                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }

        public decimal GetTotalSales()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT SUM(TotalAmount) FROM Orders";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    object result = cmd.ExecuteScalar();
                    return result != DBNull.Value ? Convert.ToDecimal(result) : 0;
                }
            }
        }

        public int GetActiveOrdersCount()
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM Orders WHERE Status <> 'Delivered'";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    object result = cmd.ExecuteScalar();
                    return result != DBNull.Value ? Convert.ToInt32(result) : 0;
                }
            }
        }

        public List<Order> GetSalesReport()
        {
            List<Order> orders = new List<Order>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT o.OrderID, o.CustomerID, 
                                o.TotalAmount, o.Status, o.OrderDate
                         FROM Orders o
                         INNER JOIN Customer c ON o.CustomerID = c.CustomerID
                         ORDER BY o.OrderDate DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(new Order
                        {
                            OrderID = (int)reader["OrderID"],
                            CustomerID = (int)reader["CustomerID"],
                            //CustomerName = reader["CustomerName"].ToString(),
                            TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                            Status = reader["Status"].ToString(),
                            OrderDate = Convert.ToDateTime(reader["OrderDate"])
                        });
                    }
                }
            }

            return orders;
        }

        public List<Order> GetCustomerOrderHistory(int customerID)
        {
            List<Order> orders = new List<Order>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = @"SELECT OrderID, TotalAmount, Status, OrderDate, CustomerID
                         FROM Orders
                         WHERE CustomerID=@CustomerID
                         ORDER BY OrderDate DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            orders.Add(new Order
                            {
                                OrderID = (int)reader["OrderID"],
                                TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                                Status = reader["Status"].ToString(),
                                OrderDate = Convert.ToDateTime(reader["OrderDate"]),
                                CustomerID = Convert.ToInt32(reader["CustomerID"])
                            });
                        }
                    }
                }
            }

            return orders;
        }

    }
}
