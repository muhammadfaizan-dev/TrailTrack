using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TrailTrack.Infrastructure.Data;
using TrailTrack.Services;

namespace TrailTrack.Web.Controllers
{
    public class BookingController : Controller
    {
        private readonly BookingService _bookingService;
        private readonly SearchService _searchService;
        private readonly AppDbContext _db;

        public BookingController(BookingService bookingService,
            SearchService searchService, AppDbContext db)
        { _bookingService = bookingService; _searchService = searchService; _db = db; }

        // GET /Booking/MyBookings
        public IActionResult MyBookings() => View();

        // GET /Booking/Book
        public IActionResult Book() => View();

        // GET /api/booking/stations
        [HttpGet("/api/booking/stations")]
        public async Task<IActionResult> GetStations()
        {
            var stations = await _db.Stations
                .Select(s => new { s.StationId, s.Name, s.City, s.Code })
                .ToListAsync();
            return Json(stations);
        }

        // GET /api/booking/search
        [HttpGet("/api/booking/search")]
        public async Task<IActionResult> Search(int from, int to, DateTime date)
        {
            try
            {
                var results = await _searchService.SearchAsync(from, to, date);
                return Json(results);
            }
            catch
            {
                return Json(new List<object>());
            }
        }

        // GET /api/booking/mybookings
        [HttpGet("/api/booking/mybookings")]
        public async Task<IActionResult> GetMyBookings(
            [FromHeader(Name = "Authorization")] string? authorization)
        {
            try
            {
                if (string.IsNullOrEmpty(authorization))
                    return Unauthorized();

                var token = authorization.Replace("Bearer ", "");
                var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(token);
                var userId = jwt.Claims.First(c =>
                    c.Type == "nameid" ||
                    c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"
                ).Value;

                var bookings = await _db.Bookings
                    .Include(b => b.Schedule).ThenInclude(s => s!.Route)
                        .ThenInclude(r => r!.OriginStation)
                    .Include(b => b.Schedule).ThenInclude(s => s!.Route)
                        .ThenInclude(r => r!.DestinationStation)
                    .Include(b => b.BookingSeats)
                    .Where(b => b.UserId == userId)
                    .OrderByDescending(b => b.BookingDate)
                    .ToListAsync();

                var result = bookings.Select(b => new {
                    b.BookingId,
                    b.PNRCode,
                    b.BookingDate,
                    b.TravelDate,
                    b.TotalFare,
                    b.Status,
                    Origin = b.Schedule?.Route?.OriginStation?.City ?? "",
                    Destination = b.Schedule?.Route?.DestinationStation?.City ?? "",
                    DepartureTime = b.Schedule?.DepartureTime.ToString(@"hh\:mm") ?? "",
                    Passengers = b.BookingSeats.Select(s => new {
                        s.PassengerName,
                        s.Age,
                        s.Gender,
                        s.Fare
                    })
                });

                return Json(result);
            }
            catch { return Unauthorized(); }
        }
        // GET /api/booking/seats
        [HttpGet("/api/booking/seats")]
        public async Task<IActionResult> GetSeats(int scheduleId, string coachType)
        {
            var schedule = await _db.Schedules
                .Include(s => s.Train)
                .FirstOrDefaultAsync(s => s.ScheduleId == scheduleId);

            if (schedule == null) return Json(new List<object>());

            var coaches = await _db.Coaches
                .Where(c => c.TrainId == schedule.TrainId && c.CoachType == coachType)
                .ToListAsync();

            var coachIds = coaches.Select(c => c.CoachId).ToList();

            var bookedSeatIds = await _db.BookingSeats
              .Where(bs => bs.Booking != null &&
                           bs.Booking.Schedule != null &&
                           bs.Booking.Schedule.ScheduleId == scheduleId)
              .Select(bs => bs.SeatId)
              .ToListAsync();

            var seats = await _db.Seats
                .Where(s => coachIds.Contains(s.CoachId))
                .Select(s => new {
                    s.SeatId,
                    s.SeatNumber,
                    s.CoachId,
                    CoachNumber = s.Coach != null ? s.Coach.CoachNumber : "",
                    IsBooked = bookedSeatIds.Contains(s.SeatId)
                })
                .ToListAsync();

            return Json(seats);
        }
        // POST /api/booking/cancel
        [HttpPost("/api/booking/cancel")]
        public async Task<IActionResult> Cancel(
            [FromBody] CancelRequest request,
            [FromHeader(Name = "Authorization")] string? authorization)
        {
            try
            {
                if (string.IsNullOrEmpty(authorization)) return Unauthorized();

                var token = authorization.Replace("Bearer ", "");
                var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(token);
                var userId = jwt.Claims.First(c =>
                    c.Type == "nameid" ||
                    c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"
                ).Value;

                var booking = await _db.Bookings
                    .FirstOrDefaultAsync(b => b.BookingId == request.BookingId
                                           && b.UserId == userId);

                if (booking is null)
                    return Json(new { message = "Booking not found." });

                var hoursLeft = (booking.DepartureTime - DateTime.UtcNow).TotalHours;
                decimal refund;
                string message;

                if (hoursLeft > 24)
                {
                    refund = booking.TotalFare;
                    message = $"Booking cancelled. Full refund of Rs.{refund:N0} will be processed.";
                }
                else if (hoursLeft > 0)
                {
                    refund = booking.TotalFare * 0.5m;
                    message = $"Booking cancelled. 50% refund of Rs.{refund:N0} will be processed.";
                }
                else
                {
                    return Json(new { message = "Cannot cancel — train has already departed." });
                }

                booking.Status = "Cancelled";
                var payment = await _db.Payments
                    .FirstOrDefaultAsync(p => p.BookingId == booking.BookingId);
                if (payment is not null)
                {
                    payment.Amount = refund;
                    payment.Status = "Refunded";
                }
                await _db.SaveChangesAsync();
                return Json(new { message });
            }
            catch (Exception ex)
            {
                return Json(new { message = "Error: " + ex.Message });
            }
        }

        // POST /api/booking/book
        [HttpPost("/api/booking/book")]
        public async Task<IActionResult> CreateBooking(
            [FromBody] BookingRequest request,
            [FromHeader(Name = "Authorization")] string? authorization)
        {
            try
            {
                if (string.IsNullOrEmpty(authorization)) return Unauthorized();

                var token = authorization.Replace("Bearer ", "");
                var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(token);
                var userId = jwt.Claims.First(c =>
                    c.Type == "nameid" ||
                    c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"
                ).Value;

                var passengers = request.Passengers
                    .Select(p => (p.SeatId, p.Name, p.Age, p.Gender)).ToList();

                var bookings = await _bookingService.CreateBookingAsync(
                    userId, request.ScheduleId, request.TravelDate,
                    passengers, request.FarePerSeat, "Card");

                var pnrs = bookings.Select(b => b.PNRCode).ToList();
                var firstBooking = bookings.First();
                var allBookingIds = bookings.Select(b => b.BookingId).ToList();

                var bookingWithSeats = await _db.Bookings
                    .Include(b => b.BookingSeats)
                        .ThenInclude(bs => bs.Seat!)
                    .Include(b => b.Schedule!)
                        .ThenInclude(s => s.Route!)
                            .ThenInclude(r => r.OriginStation!)
                    .Include(b => b.Schedule!)
                        .ThenInclude(s => s.Route!)
                            .ThenInclude(r => r.DestinationStation!)
                    .FirstOrDefaultAsync(b => b.BookingId == firstBooking.BookingId);

                // Sab bookings ke seats
                var allBookingsWithSeats = await _db.Bookings
                    .Include(b => b.BookingSeats)
                        .ThenInclude(bs => bs.Seat!)
                    .Where(b => allBookingIds.Contains(b.BookingId))
                    .ToListAsync();

                var fromCity = bookingWithSeats?.Schedule?.Route?.OriginStation?.City ?? "Lahore";
                var toCity = bookingWithSeats?.Schedule?.Route?.DestinationStation?.City ?? "Karachi";
                var seatNumbers = string.Join(", ", allBookingsWithSeats
                     .SelectMany(b => b.BookingSeats)
                     .Select(bs => bs.Seat != null ? bs.Seat.SeatNumber : bs.PassengerName));
                var coachType = await _db.Seats
                       .Include(s => s.Coach)
                       .Where(s => s.SeatId == request.Passengers.First().SeatId)
                       .Select(s => s.Coach!.CoachType)
                       .FirstOrDefaultAsync() ?? "Economy";

                var classInfo = coachType + " — " +
                    allBookingsWithSeats.SelectMany(b => b.BookingSeats).Count() + " Passenger(s)";

                var totalAmount = bookings.Sum(b => b.TotalFare);
                var travelDate = firstBooking.TravelDate.ToString("dd MMM yyyy");

                return Json(new
                {
                    success = true,
                    pnr = string.Join(", ", pnrs),
                    redirectUrl = Url.Action("BookingFlow", "FlowBuilder", new
                    {
                        id = firstBooking.BookingId,
                        from = fromCity,
                        to = toCity,
                        seats = seatNumbers,
                        classType = classInfo,
                        amount = totalAmount,
                        date = travelDate
                    })
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }

    public class CancelRequest { public int BookingId { get; set; } }
    public class BookingRequest
    {
        public int ScheduleId { get; set; }
        public DateTime TravelDate { get; set; }
        public decimal FarePerSeat { get; set; }
        public List<PassengerInfo> Passengers { get; set; } = new();
    }
    public class PassengerInfo
    {
        public int SeatId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;
    }

}