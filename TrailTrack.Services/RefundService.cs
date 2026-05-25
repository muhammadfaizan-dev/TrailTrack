using System;
using Microsoft.EntityFrameworkCore;
using TrailTrack.Core.Models;
using TrailTrack.Infrastructure.Data;

namespace TrailTrack.Services
{
    public class RefundService
    {
        private readonly AppDbContext _db;
        public RefundService(AppDbContext db) => _db = db;

        // Calculates refund amount — does NOT save to database
        public RefundResult CalculateRefund(Booking booking)
        {
            var now = DateTime.UtcNow;
            var hoursLeft = (booking.DepartureTime - now).TotalHours;

            if (now >= booking.DepartureTime)
                return new RefundResult
                {
                    IsEligible = false,
                    RefundAmount = 0,
                    DeductionPct = 100,
                    HoursLeft = 0,
                    Message = "Train ja chuki hai. Refund nahi milega."
                };

            if (booking.Status == "Cancelled")
                return new RefundResult
                {
                    IsEligible = false,
                    RefundAmount = 0,
                    DeductionPct = 100,
                    HoursLeft = hoursLeft,
                    Message = "Ye booking pehle se cancel hai."
                };

            // MORE than 24 hours left = 100% refund
            if (hoursLeft > 24)
                return new RefundResult
                {
                    IsEligible = true,
                    RefundAmount = booking.TotalFare,
                    DeductionPct = 0,
                    HoursLeft = hoursLeft,
                    Message = $"Aap {hoursLeft:F0} ghante pehle cancel kar rahe hain. " +
                              $"Poora Rs.{booking.TotalFare:N0} wapas milega."
                };

            // WITHIN 24 hours = 50% refund
            var half = booking.TotalFare * 0.5m;
            return new RefundResult
            {
                IsEligible = true,
                RefundAmount = half,
                DeductionPct = 50,
                HoursLeft = hoursLeft,
                Message = $"Sirf {hoursLeft:F1} ghante bache hain. 50% katega. " +
                          $"Rs.{half:N0} wapas milega."
            };
        }

        // Actually cancels booking and saves to database
        public async Task<RefundResult> CancelBookingAsync(int bookingId, string userId)
        {
            var booking = await _db.Bookings
                .FirstOrDefaultAsync(b => b.BookingId == bookingId && b.UserId == userId);

            if (booking is null)
                return new RefundResult
                {
                    IsEligible = false,
                    Message = "Booking nahi mili ya aapki nahi hai."
                };

            var result = CalculateRefund(booking);
            if (result.IsEligible)
            {
                booking.Status = "Cancelled";
                var payment = await _db.Payments
                    .FirstOrDefaultAsync(p => p.BookingId == bookingId);
                if (payment is not null)
                {
                    payment.Amount = result.RefundAmount;
                    payment.Status = "Refunded";
                }
                await _db.SaveChangesAsync();
            }
            return result;
        }
    }
}
