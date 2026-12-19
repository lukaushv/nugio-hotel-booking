using Microsoft.EntityFrameworkCore;
using Nugios.Domain.Models;

namespace Nugios.Infrastructure.Database
{
    public static class BookingDbSeeder
    {
        private const int InventoryDays = 60;

        public static void Seed(DbContext context)
        {
            if (context.Set<Hotel>().Any())
                return;

            AddSeedData(context);
            context.SaveChanges();
        }

        public static async Task SeedAsync(DbContext context, CancellationToken cancellationToken)
        {
            if (await context.Set<Hotel>().AnyAsync(cancellationToken))
                return;

            AddSeedData(context);
            await context.SaveChangesAsync(cancellationToken);
        }

        private static void AddSeedData(DbContext context)
        {
            var now = DateTime.UtcNow;
            var today = DateOnly.FromDateTime(now);

            context.AddRange(
                new Hotel { Id = 1, Name = "Old Town Hotel", City = "Tbilisi" },
                new Hotel { Id = 2, Name = "Seaside Hotel", City = "Batumi" });

            context.AddRange(
                new RoomType { Id = 101, HotelId = 1, Name = "Standard" },
                new RoomType { Id = 102, HotelId = 1, Name = "Deluxe" },
                new RoomType { Id = 201, HotelId = 2, Name = "Standard" },
                new RoomType { Id = 202, HotelId = 2, Name = "Suite" });

            for (var day = 1; day <= InventoryDays; day++)
                context.AddRange(CreateInventory(today, day));

            // Already deducted from room type 101 on days 1 and 2.
            context.Add(new Booking
            {
                HotelId = 1,
                RoomTypeId = 101,
                CustomerId = 1001,
                CheckInDate = today.AddDays(1),
                CheckOutDate = today.AddDays(3),
                Quantity = 1,
                TotalPrice = 200.00m,
                Currency = "EUR",
                Status = BookingStatus.Confirmed,
                CreatedAtUtc = now
            });
        }

        private static IEnumerable<HotelInventory> CreateInventory(DateOnly today, int day)
        {
            var date = today.AddDays(day);

            // Day 1-2: one room is taken by the seeded booking. Day 2: higher rate. Day 3: only one room.
            yield return day switch
            {
                1 => Night(1, 101, date, total: 5, available: 4, rate: 90m),
                2 => Night(1, 101, date, total: 5, available: 4, rate: 110m),
                3 => Night(1, 101, date, total: 1, available: 1, rate: 90m),
                _ => Night(1, 101, date, total: 5, available: 5, rate: 90m)
            };

            // Day 3: no row, so the room type is unavailable that night.
            if (day != 3)
                yield return Night(1, 102, date, total: 3, available: 3, rate: 140m);

            yield return Night(2, 201, date, total: 8, available: 8, rate: 75m);

            // Day 2: no rooms.
            var suites = day == 2 ? 0 : 2;
            yield return Night(2, 202, date, total: suites, available: suites, rate: 180m);
        }

        private static HotelInventory Night(
            int hotelId, int roomTypeId, DateOnly date, int total, int available, decimal rate) => new()
            {
                HotelId = hotelId,
                RoomTypeId = roomTypeId,
                StayDate = date,
                TotalRooms = total,
                AvailableRooms = available,
                NightlyRate = rate
            };
    }
}
