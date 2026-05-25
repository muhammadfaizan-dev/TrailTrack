using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrailTrack.Core.Models
{
    public class Coach
    {
        public int CoachId { get; set; }
        public int TrainId { get; set; }
        public string CoachNumber { get; set; } = string.Empty;
        public string CoachType { get; set; } = string.Empty;
        public int TotalSeats { get; set; }

        public Train? Train { get; set; }
        public ICollection<Seat> Seats { get; set; } = new List<Seat>();
    }
}

