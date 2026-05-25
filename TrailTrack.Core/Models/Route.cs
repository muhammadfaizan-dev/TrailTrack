using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrailTrack.Core.Models
{
    public class Route
    {
        public int RouteId { get; set; }
        public int OriginStationId { get; set; }
        public int DestinationStationId { get; set; }
        public decimal DistanceKm { get; set; }
        public int DurationMinutes { get; set; }

        public Station? OriginStation { get; set; }
        public Station? DestinationStation { get; set; }
        public ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
    }
}

