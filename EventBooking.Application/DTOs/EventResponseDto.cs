using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBooking.Application.DTOs
{
    public class EventResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int TotalCapacity { get; set; }
        public int HoldCount { get; set; }
        public int ConfirmedCount { get; set; }
        public int RemainingCapacity { get; set; }
    }
}
