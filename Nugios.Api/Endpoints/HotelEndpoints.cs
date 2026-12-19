using Nugios.Application.Dtos.Requests;
using Nugios.Application.Interfaces;

namespace Nugios.Api.Endpoints
{
    public static class HotelEndpoints
    {
        public static IEndpointRouteBuilder MapHotelEndpoints(this IEndpointRouteBuilder endpoints)
        {
            var group = endpoints.MapGroup("api/hotels")
                .WithTags("Hotels");

            group.MapGet("/{hotelId:int}/availability",
                async (
                    [AsParameters] GetAvailabilityRequest request,
                    IBookingService bookingService,
                    CancellationToken cancellationToken) =>
                {
                    var result = await bookingService.GetAvailabilityAsync(request, cancellationToken);
                    return TypedResults.Ok(result);
                });

            return endpoints;
        }
    }
}
