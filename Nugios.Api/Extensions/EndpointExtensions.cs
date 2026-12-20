using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Nugios.Api.Endpoints;

namespace Nugios.Api.Extensions
{
    public static class EndpointExtensions
    {
        public static IEndpointRouteBuilder MapEndpoints(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapHealthChecks("health/live", new HealthCheckOptions
            {
                Predicate = _ => false
            });

            endpoints.MapHealthChecks("health/ready");


            endpoints.MapBookingEndpoints();
            endpoints.MapHotelEndpoints();
            return endpoints;
        }
    }
}
