using Nugios.Application.Constants;
using Nugios.Application.Dtos.Requests;
using Nugios.Application.Dtos.Responses;
using Nugios.Application.Exceptions;
using Nugios.Application.Interfaces;
using Nugios.Domain.Models;

namespace Nugios.Application.Services
{
    public class BookingService(IBookingRepository bookingRepository, IUnitOfWork unitOfWork) : IBookingService
    {
        public async Task<CreateBookingResponse> CreateBookingAsync(CreateBookingRequest request, Guid? idempotencyKey, CancellationToken cancellationToken)
        {
            if (await FindExistingAsync(request.CustomerId, idempotencyKey, cancellationToken) is { } existing)
                return existing;

            if (!await bookingRepository.HotelExistsAsync(request.HotelId, cancellationToken))
                throw new HotelNotFoundException(request.HotelId);

            if (!await bookingRepository.RoomTypeExistsAsync(request.HotelId, request.RoomTypeId, cancellationToken))
                throw new RoomTypeNotFoundException(request.HotelId, request.RoomTypeId);

            var nights = request.CheckOut.DayNumber - request.CheckIn.DayNumber;

            try
            {


                return await unitOfWork.ExecuteInTransactionAsync(async t =>
                {
                    var updated = await bookingRepository.ReserveRoomsAsync(
                        request.HotelId, request.RoomTypeId, request.CheckIn, request.CheckOut, request.Quantity, t);

                    if (updated != nights)
                        throw new InsufficientAvailabilityException(
                            request.RoomTypeId, request.CheckIn, request.CheckOut, request.Quantity);

                    var rates = await bookingRepository.GetNightlyRatesAsync(
                        request.HotelId, request.RoomTypeId, request.CheckIn, request.CheckOut, t);

                    var booking = new Booking
                    {
                        HotelId = request.HotelId,
                        RoomTypeId = request.RoomTypeId,
                        CustomerId = request.CustomerId,
                        CheckInDate = request.CheckIn,
                        CheckOutDate = request.CheckOut,
                        Quantity = request.Quantity,
                        TotalPrice = rates.Sum() * request.Quantity,
                        Currency = Currencies.Eur,
                        Status = BookingStatus.Confirmed,
                        CreatedAtUtc = DateTime.UtcNow,
                        IdempotencyKey = idempotencyKey
                    };

                    await bookingRepository.AddAsync(booking, t);
                    return new CreateBookingResponse(
                        booking.Id, booking.Status.ToString(), booking.TotalPrice, booking.Currency);

                }, cancellationToken);
            }
            catch (Exception ex) when (idempotencyKey is not null && ex is not OperationCanceledException)
            {
                if (await FindExistingAsync(request.CustomerId, idempotencyKey, cancellationToken) is { } created)
                    return created;

                throw;
            }
        }

        public async Task<IReadOnlyList<AvailabilityResponse>> GetAvailabilityAsync(GetAvailabilityRequest request, CancellationToken cancellationToken)
        {
            if (!await bookingRepository.HotelExistsAsync(request.HotelId, cancellationToken))
                throw new HotelNotFoundException(request.HotelId);

            return await bookingRepository.GetAvailabilityAsync(request.HotelId, request.CheckIn, request.CheckOut, request.Quantity, cancellationToken);
        }

        public async Task<BookingDetailsResponse> GetBookingAsync(int bookingId, CancellationToken cancellationToken)
        {
            var booking = await bookingRepository.GetBookingAsync(bookingId, cancellationToken)
                ?? throw new BookingNotFoundException(bookingId);
            return new BookingDetailsResponse(
                booking.Id,
                booking.RoomType.Hotel.Name,
                booking.RoomTypeId,
                booking.RoomType.Name,
                booking.CustomerId,
                booking.CheckInDate,
                booking.CheckOutDate,
                booking.Quantity,
                booking.TotalPrice,
                booking.Currency,
                booking.Status.ToString(),
                DateTime.SpecifyKind(booking.CreatedAtUtc, DateTimeKind.Utc)
                );
        }

        private async Task<CreateBookingResponse?> FindExistingAsync(int customerId, Guid? idempotencyKey, CancellationToken cancellationToken)
        {
            if (idempotencyKey is not { } key)
                return null;

            var existing = await bookingRepository.GetByIdempotencyKeyAsync(customerId, key, cancellationToken);


            return existing is null ? null : new CreateBookingResponse(
                existing.Id, existing.Status.ToString(), existing.TotalPrice, existing.Currency);
        }
    }
}
