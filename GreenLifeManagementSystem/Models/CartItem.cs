using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenLifeManagementSystem.Models
{
    //public class CartItem
    //{
    //    public int ProductID { get; set; }
    //    public string ProductName { get; set; }
    //    public decimal UnitPrice { get; set; }
    //    public int Quantity { get; set; }
    //    public decimal SubTotal => UnitPrice * Quantity;
    //}

    public class CartItem
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }   // ADD THIS
        public int Quantity { get; set; }

        public decimal SubTotal
        {
            get
            {
                decimal finalPrice = UnitPrice;

                if (Discount > 0)
                {
                    finalPrice = UnitPrice - (UnitPrice * Discount / 100);
                }

                return finalPrice * Quantity;
            }
        }
    }

}
