using Nugios.Api.Options;
using Nugios.Application.Dtos.Requests;
using Nugios.Application.Interfaces;

namespace Nugios.Api.Endpoints
{
    public static class HotelEndpoints
    {
        public static IEndpointRouteBuilder MapHotelEndpoints(this IEndpointRouteBuilder endpoints)
        {
            var group = endpoints.MapGroup("api/hotels")
                .WithTags("Hotels")
                .RequireRateLimiting(RateLimitingOptions.PolicyName)
                .ProducesProblem(StatusCodes.Status429TooManyRequests)
                .ProducesProblem(StatusCodes.Status500InternalServerError);

            group.MapGet("/{hotelId:int}/availability",
                async (
                    [AsParameters] GetAvailabilityRequest request,
                    IBookingService bookingService,
                    CancellationToken cancellationToken) =>
                {
                    var result = await bookingService.GetAvailabilityAsync(request, cancellationToken);
                    return TypedResults.Ok(result);
                })
                .ProducesValidationProblem()
                .ProducesProblem(StatusCodes.Status404NotFound);

            return endpoints;
        }
    }
}
