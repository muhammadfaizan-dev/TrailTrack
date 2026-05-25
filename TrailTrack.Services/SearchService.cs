using Microsoft.EntityFrameworkCore;
using TrailTrack.Core.Models;
using TrailTrack.Infrastructure.Data;

namespace TrailTrack.Services
{
    public class SearchService
    {
        private readonly AppDbContext _db;
        public SearchService(AppDbContext db) => _db = db;

        public async Task<List<ScheduleResult>> SearchAsync(
            int originId, int destinationId, DateTime date)
        {
            var schedules = await _db.Schedules
                .Include(s => s.Train)
                .Include(s => s.Route).ThenInclude(r => r!.OriginStation)
                .Include(s => s.Route).ThenInclude(r => r!.DestinationStation)
                .Where(s => s.Route!.OriginStationId == originId &&
                            s.Route.DestinationStationId == destinationId &&
                            s.Train!.IsActive)
                .ToListAsync();

            var results = new List<ScheduleResult>();
            foreach (var s in schedules)
            {
                var booked = await _db.BookingSeats.CountAsync(bs =>
                    bs.Booking!.ScheduleId == s.ScheduleId &&
                    bs.Booking.TravelDate == date.Date &&
                    bs.Booking.Status == "Confirmed");

                var total = await _db.Coaches
                    .Where(c => c.TrainId == s.TrainId).SumAsync(c => c.TotalSeats);

                results.Add(new ScheduleResult
                {
                    ScheduleId = s.ScheduleId,
                    TrainName = s.Train!.TrainName,
                    TrainNumber = s.Train.TrainNumber,
                    Origin = s.Route!.OriginStation!.Name,
                    Destination = s.Route.DestinationStation!.Name,
                    DepartureTime = s.DepartureTime,
                    ArrivalTime = s.ArrivalTime,
                    FareEconomy = s.FareEconomy,
                    FareBusiness = s.FareBusiness,
                    FareFirst = s.FareFirst,
                    AvailableSeats = total - booked
                });
            }
            return results;
        }
    }

    public class ScheduleResult
    {
        public int ScheduleId { get; set; }
        public string TrainName { get; set; } = string.Empty;
        public string TrainNumber { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public TimeSpan DepartureTime { get; set; }
        public TimeSpan ArrivalTime { get; set; }
        public decimal FareEconomy { get; set; }
        public decimal FareBusiness { get; set; }
        public decimal FareFirst { get; set; }
        public int AvailableSeats { get; set; }
    }
}