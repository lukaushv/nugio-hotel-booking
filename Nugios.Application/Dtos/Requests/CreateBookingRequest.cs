using Nugios.Application.Attributes;
using Nugios.Application.Dtos.Requests.BaseRequests;
using System.ComponentModel.DataAnnotations;

namespace Nugios.Application.Dtos.Requests
{
    public record CreateBookingRequest : StayPeriodRequest
    {
        [Range(1, int.MaxValue)]
        public int HotelId { get; init; }
        [Range(1, int.MaxValue)]
        public int RoomTypeId { get; init; }
        [Range(1, int.MaxValue)]
        public int CustomerId { get; init; }
        [MaxRooms,Range(1, int.MaxValue)]
        public int Quantity { get; init; }


    }
}
