namespace Nugios.Legacy.Api.Models;

public class CreateBookingRequest
{
    public int HotelId { get; set; }
    public int RoomTypeId { get; set; }
    public int CustomerId { get; set; }
    public DateOnly CheckIn { get; set; }
    public DateOnly CheckOut { get; set; }
    public int Quantity { get; set; }
}

public class BookingResult
{
    public int BookingId { get; set; }
    public string Status { get; set; } = "Confirmed";
    public decimal TotalPrice { get; set; }
    public string Currency { get; set; } = "EUR";
}

public class BookingDetails
{
    public int BookingId { get; set; }
    public int HotelId { get; set; }
    public string HotelName { get; set; } = "";
    public int RoomTypeId { get; set; }
    public string RoomType { get; set; } = "";
    public int CustomerId { get; set; }
    public DateOnly CheckIn { get; set; }
    public DateOnly CheckOut { get; set; }
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }
    public string Currency { get; set; } = "EUR";
    public string Status { get; set; } = "";
    public DateTime CreatedAtUtc { get; set; }
}

public class AvailabilityResult
{
    public int RoomTypeId { get; set; }
    public string Name { get; set; } = "";
    public int AvailableRooms { get; set; }
    public decimal TotalPrice { get; set; }
    public string Currency { get; set; } = "EUR";
}
