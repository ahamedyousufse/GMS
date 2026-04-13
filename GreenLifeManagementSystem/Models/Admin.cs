using System;

namespace GreenLifeManagementSystem.Models
{
    public class Admin
    {
        public int AdminID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        public Admin()
        {
        }

        public Admin(int adminID, string username, string password)
        {
            AdminID = adminID;
            Username = username;
            Password = password;
        }
    }
}
