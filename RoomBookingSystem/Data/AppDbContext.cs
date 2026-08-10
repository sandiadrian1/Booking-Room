using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using RoomBookingSystem.Models;

namespace RoomBookingSystem.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Menu> Menus { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Booking>()
                .HasIndex(b => new { b.RoomId, b.BookingDate })
                .IsUnique()
                .HasDatabaseName("udx_room_bookingdate");
        }
    }
}
