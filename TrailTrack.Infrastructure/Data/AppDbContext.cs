using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TrailTrack.Core.Models;

namespace TrailTrack.Infrastructure.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Station> Stations { get; set; }
        public DbSet<Train> Trains { get; set; }
        public DbSet<Coach> Coaches { get; set; }
        public DbSet<Seat> Seats { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<BookingSeat> BookingSeats { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Station>()
                .HasIndex(s => s.Code).IsUnique();

            builder.Entity<Booking>()
                .HasIndex(b => b.PNRCode).IsUnique();

            // Route → Station (two FKs)
            builder.Entity<Route>()
                .HasOne(r => r.OriginStation)
                .WithMany(s => s.OriginRoutes)
                .HasForeignKey(r => r.OriginStationId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<Route>()
                .HasOne(r => r.DestinationStation)
                .WithMany(s => s.DestinationRoutes)
                .HasForeignKey(r => r.DestinationStationId)
                .OnDelete(DeleteBehavior.NoAction);

            // Booking → User
            builder.Entity<Booking>()
                .HasOne(b => b.User)
                .WithMany()
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            // Booking → Schedule
            builder.Entity<Booking>()
                .HasOne(b => b.Schedule)
                .WithMany(s => s.Bookings)
                .HasForeignKey(b => b.ScheduleId)
                .OnDelete(DeleteBehavior.NoAction);

            // BookingSeat → Booking
            builder.Entity<BookingSeat>()
                .HasOne(bs => bs.Booking)
                .WithMany(b => b.BookingSeats)
                .HasForeignKey(bs => bs.BookingId)
                .OnDelete(DeleteBehavior.NoAction);

            // BookingSeat → Seat
            builder.Entity<BookingSeat>()
                .HasOne(bs => bs.Seat)
                .WithMany()
                .HasForeignKey(bs => bs.SeatId)
                .OnDelete(DeleteBehavior.NoAction);

            // Payment → Booking
            builder.Entity<Payment>()
                .HasOne(p => p.Booking)
                .WithOne(b => b.Payment)
                .HasForeignKey<Payment>(p => p.BookingId)
                .OnDelete(DeleteBehavior.NoAction);

            // Coach → Train
            builder.Entity<Coach>()
                .HasOne(c => c.Train)
                .WithMany(t => t.Coaches)
                .HasForeignKey(c => c.TrainId)
                .OnDelete(DeleteBehavior.NoAction);

            // Seat → Coach
            builder.Entity<Seat>()
                .HasOne(s => s.Coach)
                .WithMany(c => c.Seats)
                .HasForeignKey(s => s.CoachId)
                .OnDelete(DeleteBehavior.NoAction);

            // Schedule → Train
            builder.Entity<Schedule>()
                .HasOne(s => s.Train)
                .WithMany(t => t.Schedules)
                .HasForeignKey(s => s.TrainId)
                .OnDelete(DeleteBehavior.NoAction);

            // Schedule → Route
            builder.Entity<Schedule>()
                .HasOne(s => s.Route)
                .WithMany(r => r.Schedules)
                .HasForeignKey(s => s.RouteId)
                .OnDelete(DeleteBehavior.NoAction);

            // Money columns
            builder.Entity<Booking>()
                .Property(b => b.TotalFare).HasColumnType("decimal(10,2)");
            builder.Entity<Payment>()
                .Property(p => p.Amount).HasColumnType("decimal(10,2)");
            builder.Entity<Schedule>()
                .Property(s => s.FareEconomy).HasColumnType("decimal(10,2)");
            builder.Entity<Schedule>()
                .Property(s => s.FareBusiness).HasColumnType("decimal(10,2)");
            builder.Entity<Schedule>()
                .Property(s => s.FareFirst).HasColumnType("decimal(10,2)");
            builder.Entity<BookingSeat>()
                .Property(bs => bs.Fare).HasColumnType("decimal(10,2)");
            builder.Entity<Route>()
                .Property(r => r.DistanceKm).HasColumnType("decimal(8,2)");
        }
    }
}