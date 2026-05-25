using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrailTrack.Core.Models
{
    public class Train
    {
        public int TrainId { get; set; }
        public string TrainNumber { get; set; } = string.Empty;
        public string TrainName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public int TotalCoaches { get; set; }

        public ICollection<Coach> Coaches { get; set; } = new List<Coach>();
        public ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
    }
}

