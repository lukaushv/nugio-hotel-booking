using Microsoft.EntityFrameworkCore;
using Nugios.Application.Constants;
using Nugios.Application.Dtos.Responses;
using Nugios.Application.Interfaces;
using Nugios.Domain.Models;
using Nugios.Infrastructure.Database;

namespace Nugios.Infrastructure.Repositories
{
    public class BookingRepository(BookingDbContext dbContext) : IBookingRepository
    {
        public async Task AddAsync(Booking booking, CancellationToken cancellationToken)
        {
            dbContext.Bookings.Add(booking);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<AvailabilityResponse>> GetAvailabilityAsync(int hotelId, DateOnly checkIn, DateOnly checkOut, int quantity, CancellationToken cancellationToken)
        {
            var nights = (checkOut.DayNumber - checkIn.DayNumber);
            var availability = await dbContext.HotelInventory
                .Where(hi => hi.HotelId == hotelId && hi.StayDate >= checkIn && hi.StayDate < checkOut && hi.AvailableRooms >= quantity)
                .GroupBy(hi => new { hi.RoomTypeId, hi.RoomType.Name })
                .Where(g => g.Count() == nights)
                .OrderBy(g => g.Key.RoomTypeId)
                .Select(g => new AvailabilityResponse
                (
                    g.Key.RoomTypeId,
                    g.Key.Name,
                    g.Min(hi => hi.AvailableRooms),
                    g.Sum(hi => hi.NightlyRate) * quantity,
                    Currencies.Eur

                ))
                .ToListAsync(cancellationToken);

            return availability;
        }

        public async Task<Booking?> GetBookingAsync(int bookingId, CancellationToken cancellationToken)
        {
            return await dbContext.Bookings
                .Include(b => b.RoomType)
                .ThenInclude(rt => rt.Hotel)
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == bookingId, cancellationToken);
        }

        public async Task<Booking?> GetByIdempotencyKeyAsync(int customerId, Guid idempotencyKey, CancellationToken cancellationToken)
        {
            return await dbContext.Bookings
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.IdempotencyKey == idempotencyKey && b.CustomerId == customerId, cancellationToken);
        }

        public async Task<IReadOnlyList<decimal>> GetNightlyRatesAsync(int hotelId, int roomTypeId, DateOnly checkIn, DateOnly checkOut, CancellationToken cancellationToken)
        {
            return await dbContext.HotelInventory
                .Where(hi => hi.HotelId == hotelId && hi.RoomTypeId == roomTypeId && hi.StayDate >= checkIn && hi.StayDate < checkOut)
                .OrderBy(hi => hi.StayDate)
                .Select(hi => hi.NightlyRate)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> HotelExistsAsync(int hotelId, CancellationToken cancellationToken)
        {
            return await dbContext.Hotels.AnyAsync(h => h.Id == hotelId, cancellationToken);

        }

        public async Task<int> ReserveRoomsAsync(int hotelId, int roomTypeId, DateOnly checkIn, DateOnly checkOut, int quantity, CancellationToken cancellationToken)
        {
            return await dbContext.HotelInventory
                .Where(hi => hi.HotelId == hotelId && hi.RoomTypeId == roomTypeId && hi.StayDate >= checkIn && hi.StayDate < checkOut && hi.AvailableRooms >= quantity)
                .ExecuteUpdateAsync(s =>
                s.SetProperty(hi => hi.AvailableRooms, hi => hi.AvailableRooms - quantity), cancellationToken);
        }

        public async Task<bool> RoomTypeExistsAsync(int hotelId, int roomTypeId, CancellationToken cancellationToken)
        {
            return await dbContext.RoomTypes.AnyAsync(rt => rt.Id == roomTypeId && rt.HotelId == hotelId, cancellationToken);
        }
    }
}
