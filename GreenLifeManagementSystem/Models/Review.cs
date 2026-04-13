using System;

namespace GreenLifeManagementSystem.Models
{
    public class Review
    {
        public int ReviewID { get; set; }
        public int ProductID { get; set; }
        public int CustomerID { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime ReviewDate { get; set; }

        public Review()
        {
        }

        public Review(int reviewID, int productID, int customerID, int rating, string comment, DateTime reviewDate)
        {
            ReviewID = reviewID;
            ProductID = productID;
            CustomerID = customerID;
            Rating = rating;
            Comment = comment;
            ReviewDate = reviewDate;
        }
    }
}
