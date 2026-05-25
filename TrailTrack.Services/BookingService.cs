using Microsoft.EntityFrameworkCore;
using TrailTrack.Core.Models;
using TrailTrack.Infrastructure.Data;
using TrailTrack.Infrastructure.Repositories;

namespace TrailTrack.Services
{
    public class BookingService
    {
        private readonly AppDbContext _db;
        private readonly BookingRepository _repo;

        public BookingService(AppDbContext db, BookingRepository repo)
        { _db = db; _repo = repo; }

        public async Task<bool> IsSeatAvailableAsync(int seatId, int scheduleId, DateTime travelDate)
        {
            return !await _db.BookingSeats.AnyAsync(bs =>
                bs.SeatId == seatId &&
                bs.Booking!.ScheduleId == scheduleId &&
                bs.Booking.TravelDate == travelDate.Date &&
                bs.Booking.Status == "Confirmed");
        }

        public async Task<List<Booking>> CreateBookingAsync(
            string userId, int scheduleId, DateTime travelDate,
            List<(int SeatId, string Name, int Age, string Gender)> passengers,
            decimal farePerSeat, string paymentMethod = "Card")
        {
            var schedule = await _db.Schedules.FindAsync(scheduleId)
                           ?? throw new Exception("Schedule not found.");

            var departureDateTime = travelDate.Date + schedule.DepartureTime;
            var bookings = new List<Booking>();

            foreach (var (seatId, name, age, gender) in passengers)
            {
                var pnr = await _repo.GeneratePNRAsync();

                var booking = new Booking
                {
                    UserId = userId,
                    ScheduleId = scheduleId,
                    PNRCode = pnr,
                    TravelDate = travelDate.Date,
                    DepartureTime = departureDateTime,
                    TotalFare = farePerSeat,
                    Status = "Confirmed"
                };

                booking.BookingSeats.Add(new BookingSeat
                {
                    SeatId = seatId,
                    PassengerName = name,
                    Age = age,
                    Gender = gender,
                    Fare = farePerSeat
                });

                var saved = await _repo.CreateAsync(booking);

                _db.Payments.Add(new Payment
                {
                    BookingId = saved.BookingId,
                    Amount = farePerSeat,
                    Method = paymentMethod,
                    Status = "Success"
                });

                bookings.Add(saved);
            }

            await _db.SaveChangesAsync();
            return bookings;
        }
    }
}