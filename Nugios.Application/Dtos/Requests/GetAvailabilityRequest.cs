namespace Nugios.Application.Dtos.Requests
{
    public record GetAvailabilityRequest
    {
        public int HotelId { get; init; }
        public DateOnly CheckIn { get; init; }
        public DateOnly CheckOut { get; init; }
        public int Quantity { get; init; }
    }
}
