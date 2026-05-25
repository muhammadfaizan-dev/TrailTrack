using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrailTrack.Core.Models
{
    public class RefundResult
    {
        public bool IsEligible { get; set; }
        public decimal RefundAmount { get; set; }
        public decimal DeductionPct { get; set; }
        public double HoursLeft { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}

