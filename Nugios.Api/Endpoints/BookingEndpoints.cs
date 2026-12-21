using Microsoft.AspNetCore.Mvc;
using Nugios.Api.Options;
using Nugios.Application.Dtos.Requests;
using Nugios.Application.Interfaces;

namespace Nugios.Api.Endpoints
{
    public static class BookingEndpoints
    {
        public static IEndpointRouteBuilder MapBookingEndpoints(this IEndpointRouteBuilder endpoints)
        {
            var group = endpoints.MapGroup("api/bookings")
                .WithTags("Bookings")
                .RequireRateLimiting(RateLimitingOptions.PolicyName)
                .ProducesProblem(StatusCodes.Status429TooManyRequests)
                .ProducesProblem(StatusCodes.Status500InternalServerError);

            group.MapPost("/",
                async (
                    [FromHeader(Name = "Idempotency-Key")] Guid? idempotencyKey,
                    [FromBody] CreateBookingRequest request,
                    IBookingService bookingService,
                    CancellationToken cancellationToken) =>
                {
                    var result = await bookingService.CreateBookingAsync(request, idempotencyKey, cancellationToken);

                    return TypedResults.Created($"/api/bookings/{result.bookingId}", result);
                })
                .ProducesValidationProblem()
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status409Conflict);

            group.MapGet("/{bookingId:int}",
                async (
                    int bookingId,
                    IBookingService bookingService,
                    CancellationToken cancellationToken) =>
                {

                    var result = await bookingService.GetBookingAsync(bookingId, cancellationToken);
                    return TypedResults.Ok(result);
                })
                .ProducesProblem(StatusCodes.Status404NotFound);

            return endpoints;
        }
    }
}
