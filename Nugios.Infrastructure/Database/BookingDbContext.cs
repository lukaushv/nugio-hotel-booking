using Microsoft.EntityFrameworkCore;
using Nugios.Domain.Models;

namespace Nugios.Infrastructure.Database
{
    public class BookingDbContext(DbContextOptions<BookingDbContext> options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(BookingDbContext).Assembly);
        }

        public DbSet<RoomType> RoomTypes { get; set; }
        public DbSet<Hotel> Hotels { get; set; }
        public DbSet<HotelInventory> HotelInventory { get; set; }
        public DbSet<Booking> Bookings { get; set; }
    }
}
