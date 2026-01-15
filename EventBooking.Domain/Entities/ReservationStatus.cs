using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBooking.Domain.Entities
{
    public enum ReservationStatus
    {
        Hold = 1,      
        Confirmed = 2, 
        Expired = 3    
    }

    public class Reservation
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public int UserId { get; set; } 
        public User User { get; set; } = null!; 
        public Event Event { get; set; }
        public ReservationStatus Status { get; set; }
        public DateTime HoldExpiration { get; set; } 
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

}
