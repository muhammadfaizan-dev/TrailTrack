using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrailTrack.Core.Models
{
    public class Seat
    {
        public int SeatId { get; set; }
        public int CoachId { get; set; }
        public string SeatNumber { get; set; } = string.Empty;
        public int SeatRow { get; set; }
        public int SeatColumn { get; set; }
        public bool IsWindowSeat { get; set; } = false;

        public Coach? Coach { get; set; }
    }
}

