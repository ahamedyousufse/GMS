using System;

namespace GreenLifeManagementSystem.Models
{
    public class Customer
    {
        public int CustomerID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }

        public Customer()
        {
        }

        public Customer(int customerID, string fullName, string email, string password, string phone, string address)
        {
            CustomerID = customerID;
            FullName = fullName;
            Email = email;
            Password = password;
            Phone = phone;
            Address = address;
        }
    }
}
