using System;

namespace GreenLifeManagementSystem.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Supplier { get; set; }
        public decimal Discount { get; set; }
        public decimal FinalPrice
        {
            get
            {
                if (Discount > 0)
                    return Price - (Price * Discount / 100);

                return Price;
            }
        }


        public Product()
        {
        }

        public Product(int productID, string name, string category, decimal price, int stock, string supplier, decimal discount)
        {
            ProductID = productID;
            Name = name;
            Category = category;
            Price = price;
            Stock = stock;
            Supplier = supplier;
            Discount = discount;
        }
    }
}
