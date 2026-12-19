using Nugios.Application.Constants;

namespace Nugios.Application.Exceptions
{
    public sealed class InsufficientAvailabilityException(int roomTypeId, DateOnly checkIn, DateOnly checkOut, int quantity)
        : BusinessException(ErrorCodes.InsufficientAvailability, $"Room type {roomTypeId} does not have {quantity} room(s) available for every night from {checkIn:yyyy-MM-dd} to {checkOut:yyyy-MM-dd}.");
}
