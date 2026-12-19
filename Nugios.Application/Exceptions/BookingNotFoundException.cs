using Nugios.Application.Constants;

namespace Nugios.Application.Exceptions
{
    public sealed class BookingNotFoundException(int bookingId)
        : BusinessException(ErrorCodes.BookingNotFound, $"Booking {bookingId} was not found.");
}
