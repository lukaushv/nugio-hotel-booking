using Nugios.Application.Attributes;
using Nugios.Application.Dtos.Requests.BaseRequests;

namespace Nugios.Application.Dtos.Requests
{
    public record CreateBookingRequest : StayPeriodRequest
    {
        [Positive]
        public int HotelId { get; init; }
        [Positive]
        public int RoomTypeId { get; init; }
        [Positive]
        public int CustomerId { get; init; }
        [MaxRooms, Positive]
        public int Quantity { get; init; }


    }
}
