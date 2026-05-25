using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrailTrack.Core.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int BookingId { get; set; }
        public decimal Amount { get; set; }
        public string Method { get; set; } = "Card";
        public string? TransactionId { get; set; }
        public DateTime PaidAt { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Success";

        public Booking? Booking { get; set; }
    }
}
