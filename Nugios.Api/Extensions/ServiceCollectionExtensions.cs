using Microsoft.EntityFrameworkCore;
using Nugios.Infrastructure.Database;

namespace Nugios.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOpenApi();

            services.AddDbContext<BookingDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
                    .UseSeeding((context, _) => BookingDbSeeder.Seed(context))
                    .UseAsyncSeeding((context, _, cancellationToken) => BookingDbSeeder.SeedAsync(context, cancellationToken)));

            return services;
        }
    }
}
