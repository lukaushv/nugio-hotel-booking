namespace Nugios.Domain.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int HotelId { get; set; }
        public int RoomTypeId { get; set; }
        public int CustomerId { get; set; }
        public DateOnly CheckInDate { get; set; }
        public DateOnly CheckOutDate { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public required string Currency { get; set; }
        public BookingStatus Status { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public Guid? IdempotencyKey { get; set; }

        public RoomType RoomType { get; set; } = null!;
    }
}
