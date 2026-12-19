namespace Nugios.Application.Dtos.Responses
{
    public record CreateBookingResponse(
        int bookingId,
        string status,
        decimal totalPrice,
        string currency);
}
