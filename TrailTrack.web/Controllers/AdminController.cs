using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrailTrack.Core.Models;
using TrailTrack.Infrastructure.Data;

namespace TrailTrack.Web.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;
        public AdminController(AppDbContext db) { _db = db; }

        public IActionResult Dashboard() => View();
        public IActionResult Trains() => View();
        public IActionResult Stations() => View();
        public IActionResult Schedules() => View();
        public IActionResult Bookings() => View();

        // ── Stations API ──────────────────────────────────────
        [HttpGet("/api/admin/stations")]
        public async Task<IActionResult> GetStations()
        {
            var list = await _db.Stations.ToListAsync();
            return Json(list);
        }

        [HttpPost("/api/admin/stations/add")]
        public async Task<IActionResult> AddStation([FromBody] Station s)
        {
            _db.Stations.Add(s);
            await _db.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpPost("/api/admin/stations/delete/{id}")]
        public async Task<IActionResult> DeleteStation(int id)
        {
            var s = await _db.Stations.FindAsync(id);
            if (s is null) return Json(new { success = false });
            _db.Stations.Remove(s);
            await _db.SaveChangesAsync();
            return Json(new { success = true });
        }

        // ── Trains API ────────────────────────────────────────
        [HttpGet("/api/admin/trains")]
        public async Task<IActionResult> GetTrains()
        {
            var list = await _db.Trains.ToListAsync();
            return Json(list);
        }

        [HttpPost("/api/admin/trains/add")]
        public async Task<IActionResult> AddTrain([FromBody] Train t)
        {
            _db.Trains.Add(t);
            await _db.SaveChangesAsync();
            return Json(new { success = true });
        }

        [HttpPost("/api/admin/trains/delete/{id}")]
        public async Task<IActionResult> DeleteTrain(int id)
        {
            var t = await _db.Trains.FindAsync(id);
            if (t is null) return Json(new { success = false });
            _db.Trains.Remove(t);
            await _db.SaveChangesAsync();
            return Json(new { success = true });
        }

        // ── Schedules API ─────────────────────────────────────
        [HttpGet("/api/admin/schedules")]
        public async Task<IActionResult> GetSchedules()
        {
            var list = await _db.Schedules
                .Include(s => s.Train)
                .Include(s => s.Route).ThenInclude(r => r!.OriginStation)
                .Include(s => s.Route).ThenInclude(r => r!.DestinationStation)
                .Select(s => new {
                    s.ScheduleId,
                    TrainName = s.Train!.TrainName,
                    TrainNumber = s.Train.TrainNumber,
                    Origin = s.Route!.OriginStation!.City,
                    Destination = s.Route.DestinationStation!.City,
                    Departure = s.DepartureTime.ToString(@"hh\:mm"),
                    Arrival = s.ArrivalTime.ToString(@"hh\:mm"),
                    s.DaysOfOperation,
                    s.FareEconomy,
                    s.FareBusiness,
                    s.FareFirst
                }).ToListAsync();
            return Json(list);
        }

        [HttpPost("/api/admin/schedules/delete/{id}")]
        public async Task<IActionResult> DeleteSchedule(int id)
        {
            var s = await _db.Schedules.FindAsync(id);
            if (s is null) return Json(new { success = false });
            _db.Schedules.Remove(s);
            await _db.SaveChangesAsync();
            return Json(new { success = true });
        }

        // ── All Bookings API ──────────────────────────────────
        [HttpGet("/api/admin/bookings")]
        public async Task<IActionResult> GetAllBookings()
        {
            var list = await _db.Bookings
                .Include(b => b.User)
                .Include(b => b.Schedule).ThenInclude(s => s!.Route)
                    .ThenInclude(r => r!.OriginStation)
                .Include(b => b.Schedule).ThenInclude(s => s!.Route)
                    .ThenInclude(r => r!.DestinationStation)
                .OrderByDescending(b => b.BookingDate)
                .Select(b => new {
                    b.BookingId,
                    b.PNRCode,
                    b.BookingDate,
                    b.TravelDate,
                    b.TotalFare,
                    b.Status,
                    PassengerName = b.User!.FullName,
                    Email = b.User.Email,
                    Origin = b.Schedule!.Route!.OriginStation!.City,
                    Destination = b.Schedule.Route.DestinationStation!.City
                }).ToListAsync();
            return Json(list);
        }

        // ── Dashboard Stats ───────────────────────────────────
        [HttpGet("/api/admin/stats")]
        public async Task<IActionResult> GetStats()
        {
            var totalBookings = await _db.Bookings.CountAsync();
            var totalRevenue = await _db.Bookings
                .Where(b => b.Status == "Confirmed")
                .SumAsync(b => b.TotalFare);
            var totalUsers = await _db.Users.CountAsync();
            var totalTrains = await _db.Trains.CountAsync();
            var totalStations = await _db.Stations.CountAsync();
            var todayBookings = await _db.Bookings
                .CountAsync(b => b.BookingDate.Date == DateTime.UtcNow.Date);

            return Json(new
            {
                totalBookings,
                totalRevenue,
                totalUsers,
                totalTrains,
                totalStations,
                todayBookings
            });
        }
        public async Task<IActionResult> DownloadReport()
        {
            // Real data database se
            var totalBookings = await _db.Bookings.CountAsync();
            var totalRevenue = await _db.Bookings
                .Where(b => b.Status != "Cancelled")
                .SumAsync(b => b.TotalFare);
            var activeTrains = await _db.Trains.CountAsync(t => t.IsActive);
            var cancellations = await _db.Bookings.CountAsync(b => b.Status == "Cancelled");

            var topRoutes = await _db.Bookings
                .Where(b => b.Status != "Cancelled")
                .Include(b => b.Schedule!).ThenInclude(s => s.Route!)
                    .ThenInclude(r => r.OriginStation!)
                .Include(b => b.Schedule!).ThenInclude(s => s.Route!)
                    .ThenInclude(r => r.DestinationStation!)
                .GroupBy(b => new {
                    Origin = b.Schedule!.Route!.OriginStation!.City,
                    Destination = b.Schedule!.Route!.DestinationStation!.City
                })
                .Select(g => new {
                    Route = g.Key.Origin + " → " + g.Key.Destination,
                    Bookings = g.Count(),
                    Revenue = g.Sum(b => b.TotalFare)
                })
                .OrderByDescending(r => r.Bookings)
                .Take(5)
                .ToListAsync();

            var recentBookings = await _db.Bookings
                .Include(b => b.BookingSeats)
                .Include(b => b.Schedule!).ThenInclude(s => s.Route!)
                    .ThenInclude(r => r.OriginStation!)
                .Include(b => b.Schedule!).ThenInclude(s => s.Route!)
                    .ThenInclude(r => r.DestinationStation!)
                .OrderByDescending(b => b.BookingDate)
                .Take(10)
                .ToListAsync();

            // Routes table rows
            var routeRows = string.Join("", topRoutes.Select((r, i) => $@"
        <tr>
            <td>{i + 1}</td>
            <td>{r.Route}</td>
            <td>{r.Bookings:N0}</td>
            <td>Rs. {r.Revenue:N0}</td>
            <td><span class='badge {(r.Bookings > 500 ? "badge-green" : "badge-blue")}'>
                {(r.Bookings > 500 ? "High Demand" : "Medium")}
            </span></td>
        </tr>"));

            // Bookings table rows
            var bookingRows = string.Join("", recentBookings.Select(b => $@"
        <tr>
            <td>#TT-{b.BookingId}</td>
            <td>{b.BookingSeats.FirstOrDefault()?.PassengerName ?? "N/A"}</td>
            <td>{b.Schedule?.Route?.OriginStation?.Code ?? ""} → {b.Schedule?.Route?.DestinationStation?.Code ?? ""}</td>
            <td>{b.BookingSeats.FirstOrDefault()?.Fare ?? 0}</td>
            <td>Rs. {b.TotalFare:N0}</td>
            <td>{b.BookingDate:dd MMM yyyy}</td>
        </tr>"));

            var html = $@"
    <!DOCTYPE html>
    <html>
    <head>
    <style>
        body {{ font-family: Arial, sans-serif; padding: 30px; color: #1a1a1a; }}
        .header {{ background: #1a3a6b; color: white; padding: 20px 30px; border-radius: 8px; margin-bottom: 24px; }}
        .header h1 {{ margin: 0; font-size: 22px; }}
        .header p {{ margin: 4px 0 0; opacity: 0.7; font-size: 13px; }}
        .stats {{ display: grid; grid-template-columns: repeat(4, 1fr); gap: 16px; margin-bottom: 24px; }}
        .stat {{ background: #f8f9fa; border-radius: 8px; padding: 16px; border-left: 4px solid #1a3a6b; }}
        .stat-val {{ font-size: 24px; font-weight: bold; color: #1a3a6b; }}
        .stat-lbl {{ font-size: 12px; color: #666; margin-top: 4px; }}
        table {{ width: 100%; border-collapse: collapse; margin-top: 8px; }}
        th {{ background: #1a3a6b; color: white; padding: 10px 12px; text-align: left; font-size: 12px; }}
        td {{ padding: 9px 12px; font-size: 13px; border-bottom: 1px solid #eee; }}
        tr:nth-child(even) td {{ background: #f8f9fa; }}
        .section-title {{ font-size: 15px; font-weight: bold; color: #1a3a6b; margin: 20px 0 10px; border-bottom: 2px solid #1a3a6b; padding-bottom: 6px; }}
        .badge {{ padding: 3px 10px; border-radius: 99px; font-size: 11px; font-weight: 500; }}
        .badge-green {{ background: #d1f5e3; color: #085041; }}
        .badge-blue {{ background: #dbeafe; color: #1e3a5f; }}
        .footer {{ margin-top: 30px; text-align: center; font-size: 11px; color: #999; border-top: 1px solid #eee; padding-top: 16px; }}
    </style>
    </head>
    <body>
        <div class='header'>
            <h1>🚂 TrailTrack — Monthly Report</h1>
            <p>Generated on: {DateTime.Now:dddd, MMMM dd yyyy — hh:mm tt} | Lahore, Pakistan</p>
        </div>

        <div class='stats'>
            <div class='stat'>
                <div class='stat-val'>{totalBookings:N0}</div>
                <div class='stat-lbl'>Total Bookings</div>
            </div>
            <div class='stat'>
                <div class='stat-val'>Rs. {totalRevenue:N0}</div>
                <div class='stat-lbl'>Total Revenue</div>
            </div>
            <div class='stat'>
                <div class='stat-val'>{activeTrains}</div>
                <div class='stat-lbl'>Active Trains</div>
            </div>
            <div class='stat'>
                <div class='stat-val'>{cancellations}</div>
                <div class='stat-lbl'>Cancellations</div>
            </div>
        </div>

        <div class='section-title'>Top Routes — This Month</div>
        <table>
            <thead>
                <tr>
                    <th>#</th><th>Route</th><th>Bookings</th>
                    <th>Revenue</th><th>Status</th>
                </tr>
            </thead>
            <tbody>{routeRows}</tbody>
        </table>

        <div class='section-title'>Recent Bookings</div>
        <table>
            <thead>
                <tr>
                    <th>Booking ID</th><th>Passenger</th><th>Route</th>
                    <th>Class</th><th>Amount</th><th>Date</th>
                </tr>
            </thead>
            <tbody>{bookingRows}</tbody>
        </table>

        <div class='footer'>
            TrailTrack — Pakistan's Modern Railway System | support@trailtrack.pk | © {DateTime.Now.Year} Manahil Saeed & Muhammad Faizan
        </div>
    </body>
    </html>";

            var bytes = System.Text.Encoding.UTF8.GetBytes(html);
            return File(bytes, "text/html", $"TrailTrack-Report-{DateTime.Now:MMM-yyyy}.html");
        }
    }
}