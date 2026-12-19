namespace Nugios.Application.Dtos.Responses
{
    public record AvailabilityResponse(
        int roomTypeId,
        string name,
        int availableRooms,
        decimal totalPrice,
        string currency);
}
