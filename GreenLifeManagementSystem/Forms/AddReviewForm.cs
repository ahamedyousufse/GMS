using GreenLifeManagementSystem.DataAccess;
using GreenLifeManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GreenLifeManagementSystem.Forms
{
    public partial class AddReviewForm : Form
    {
        //public AddReviewForm()
        //{
        //    InitializeComponent();
        //}

        private int _productID;
        private int _customerID;
        private ReviewRepository _reviewRepo;

        public AddReviewForm(int productID, int customerID, string connectionString)
        {
            InitializeComponent();
            _productID = productID;
            _customerID = customerID;
            _reviewRepo = new ReviewRepository();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            Review review = new Review
            {
                ProductID = _productID,
                CustomerID = _customerID,
                Rating = (int)nudRating.Value,
                Comment = txtComment.Text
            };

            _reviewRepo.AddReview(review);

            MessageBox.Show("Review submitted successfully!");
            this.Close();
        }
    }
}
