using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrailTrack.Core.Models
{
    public class Booking
    {
        public int BookingId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int ScheduleId { get; set; }
        public string PNRCode { get; set; } = string.Empty;
        public DateTime BookingDate { get; set; } = DateTime.UtcNow;
        public DateTime TravelDate { get; set; }

        // Used for 24-hour refund rule:
        // If (DepartureTime - DateTime.UtcNow).TotalHours > 24 => 100% refund
        // If (DepartureTime - DateTime.UtcNow).TotalHours <= 24 => 50% refund
        public DateTime DepartureTime { get; set; }

        public decimal TotalFare { get; set; }
        public string Status { get; set; } = "Confirmed";

        public ApplicationUser? User { get; set; }
        public Schedule? Schedule { get; set; }
        public ICollection<BookingSeat> BookingSeats { get; set; } = new List<BookingSeat>();
        public Payment? Payment { get; set; }
    }
}
