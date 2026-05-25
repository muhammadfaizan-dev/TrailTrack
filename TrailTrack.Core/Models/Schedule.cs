using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrailTrack.Core.Models
{
    public class Schedule
    {
        public int ScheduleId { get; set; }
        public int TrainId { get; set; }
        public int RouteId { get; set; }
        public TimeSpan DepartureTime { get; set; }
        public TimeSpan ArrivalTime { get; set; }
        public string DaysOfOperation { get; set; } = string.Empty;
        public decimal FareEconomy { get; set; }
        public decimal FareBusiness { get; set; }
        public decimal FareFirst { get; set; }

        public Train? Train { get; set; }
        public Route? Route { get; set; }
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}

