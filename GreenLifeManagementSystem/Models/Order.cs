using System;

namespace GreenLifeManagementSystem.Models
{
    public class Order
    {
        public int OrderID { get; set; }
        public int CustomerID { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }

        public Order()
        {
        }

        public Order(int orderID, int customerID, DateTime orderDate, decimal totalAmount, string status)
        {
            OrderID = orderID;
            CustomerID = customerID;
            OrderDate = orderDate;
            TotalAmount = totalAmount;
            Status = status;
        }
    }
}
