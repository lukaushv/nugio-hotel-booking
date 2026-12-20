using Nugios.Application.Dtos.Requests;
using Nugios.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Nugios.Api.Endpoints
{
    public static class BookingEndpoints
    {
        public static IEndpointRouteBuilder MapBookingEndpoints(this IEndpointRouteBuilder endpoints)
        {
            var group = endpoints.MapGroup("api/bookings")
                .WithTags("Bookings");

            group.MapPost("/", 
                async (
                    [FromHeader(Name = "Idempotency-Key")] Guid? idempotencyKey,
                    [FromBody] CreateBookingRequest request,
                    IBookingService bookingService,
                    CancellationToken cancellationToken) =>
                {
                    var result = await bookingService.CreateBookingAsync(request, idempotencyKey, cancellationToken);

                    return TypedResults.Created($"/api/bookings/{result.bookingId}", result);
                });

            group.MapGet("/{bookingId:int}",
                async (
                    int bookingId,
                    IBookingService bookingService,
                    CancellationToken cancellationToken) =>
                {

                    var result = await bookingService.GetBookingAsync(bookingId, cancellationToken);
                    return TypedResults.Ok(result);
                });

            return endpoints;
        }
    }
}
