using System;

namespace RestaurantBookingSystem.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }

        public string Name { get; set; }="";

        public string Email { get; set; }="";

        public int Phone { get; set; }

        public string Password { get; set; }="";
    }
}