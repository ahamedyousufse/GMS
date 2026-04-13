using System;

namespace GreenLifeManagementSystem.Models
{
    public class OrderDetails
    {
        public int OrderDetailsID { get; set; }
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public OrderDetails()
        {
        }

        public OrderDetails(int orderDetailsID, int orderID, int productID, int quantity, decimal unitPrice)
        {
            OrderDetailsID = orderDetailsID;
            OrderID = orderID;
            ProductID = productID;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }
    }
}
