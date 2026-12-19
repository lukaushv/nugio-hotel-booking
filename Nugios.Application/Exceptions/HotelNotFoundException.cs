using Nugios.Application.Constants;

namespace Nugios.Application.Exceptions
{
    public sealed class HotelNotFoundException(int hotelId)
        : BusinessException(ErrorCodes.HotelNotFound, $"Hotel {hotelId} was not found.");
}
