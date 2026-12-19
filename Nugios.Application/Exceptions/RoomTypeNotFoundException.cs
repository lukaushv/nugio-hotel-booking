using Nugios.Application.Constants;

namespace Nugios.Application.Exceptions
{
    public sealed class RoomTypeNotFoundException(int hotelId, int roomTypeId)
        : BusinessException(ErrorCodes.RoomTypeNotFound, $"Room type {roomTypeId} was not found in hotel {hotelId}.");
}
