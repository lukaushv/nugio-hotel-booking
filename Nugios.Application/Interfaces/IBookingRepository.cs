using Nugios.Application.Dtos.Responses;
using Nugios.Domain.Models;

namespace Nugios.Application.Interfaces
{
    public interface IBookingRepository
    {
        Task<bool> HotelExistsAsync(int hotelId, CancellationToken cancellationToken);
        Task<bool> RoomTypeExistsAsync(int hotelId, int roomTypeId, CancellationToken cancellationToken);
        Task<IReadOnlyList<AvailabilityResponse>> GetAvailabilityAsync(int hotelId, DateOnly checkIn, DateOnly checkOut, int quantity, CancellationToken cancellationToken);
        Task<int> ReserveRoomsAsync(int hotelId, int roomTypeId, DateOnly checkIn, DateOnly checkOut, int quantity, CancellationToken cancellationToken);
        Task<IReadOnlyList<decimal>> GetNightlyRatesAsync(int hotelId, int roomTypeId, DateOnly checkIn, DateOnly checkOut, CancellationToken cancellationToken);
        Task AddAsync(Booking booking, CancellationToken cancellationToken);
        Task<Booking?> GetBookingAsync(int bookingId, CancellationToken cancellationToken);

        Task<Booking?> GetByIdempotencyKeyAsync(int customerId, Guid idempotencyKey, CancellationToken cancellationToken);
    }
}
