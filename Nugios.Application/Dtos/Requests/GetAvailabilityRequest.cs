using Nugios.Application.Attributes;
using Nugios.Application.Dtos.Requests.BaseRequests;

namespace Nugios.Application.Dtos.Requests
{
    public record GetAvailabilityRequest : StayPeriodRequest
    {
        [Positive]
        public int HotelId { get; init; }
        [MaxRooms, Positive]
        public int Quantity { get; init; }
    }
}
