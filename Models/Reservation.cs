using System;

namespace RestaurantBookingSystem.Models
{
    public class Reservation
    {
        public int ReservationId { get; set; }

        public int CustomerId { get; set; }

        public int TableId { get; set; } 

        public DateTime ReservationDate { get; set; }

        public string ReservationTime { get; set; }="";

        public int NumberOfGuests { get; set; }

        public string Status { get; set; }="";
    }
}