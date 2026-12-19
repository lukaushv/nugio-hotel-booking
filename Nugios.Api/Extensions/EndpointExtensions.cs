using Nugios.Api.Endpoints;

namespace Nugios.Api.Extensions
{
    public static class EndpointExtensions
    {
        public static IEndpointRouteBuilder MapEndpoints(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapBookingEndpoints();
            endpoints.MapHotelEndpoints();
            return endpoints;
        }
    }
}
