namespace Nugios.Application.Dtos.Responses
{
    public record BookingDetailsResponse(
        int bookingId,
        string hotelName,
        int roomTypeId,
        string roomTypeName,
        int customerId,
        DateOnly checkIn,
        DateOnly checkOut,
        int quantity,
        decimal totalPrice,
        string currency,
        string status,
        DateTime createdDateUtc
    );
}
