namespace Nugios.Application.Dtos.Requests
{
    public record CreateBookingRequest
    {
        public int HotelId { get; init; }
        public int RoomTypeId { get; init; }
        public int CustomerId { get; init; }
        public DateOnly CheckIn { get; init; }
        public DateOnly CheckOut { get; init; }
        public int Quantity { get; init; }
    }
}
