using Microsoft.EntityFrameworkCore;
using TrailTrack.Core.Models;
using TrailTrack.Infrastructure.Data;

namespace TrailTrack.Infrastructure.Repositories
{
    public class BookingRepository
    {
        private readonly AppDbContext _db;
        public BookingRepository(AppDbContext db) => _db = db;

        public async Task<List<Booking>> GetByUserIdAsync(string userId)
        {
            return await _db.Bookings
                .Include(b => b.Schedule).ThenInclude(s => s!.Route)
                    .ThenInclude(r => r!.OriginStation)
                .Include(b => b.Schedule).ThenInclude(s => s!.Route)
                    .ThenInclude(r => r!.DestinationStation)
                .Include(b => b.BookingSeats)
                .Include(b => b.Payment)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }

        public async Task<Booking?> GetByIdAsync(int bookingId)
        {
            return await _db.Bookings
                .Include(b => b.BookingSeats)
                .Include(b => b.Payment)
                .FirstOrDefaultAsync(b => b.BookingId == bookingId);
        }

        public async Task<Booking> CreateAsync(Booking booking)
        {
            _db.Bookings.Add(booking);
            await _db.SaveChangesAsync();
            return booking;
        }

        // Generate unique PNR code e.g. TT-2026-00001
        public async Task<string> GeneratePNRAsync()
        {
            var year = DateTime.UtcNow.Year;
            var count = await _db.Bookings.CountAsync();
            return $"TT-{year}-{(count + 1):D5}";
        }
    }
}