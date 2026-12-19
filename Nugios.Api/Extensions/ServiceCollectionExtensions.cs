using Microsoft.EntityFrameworkCore;
using Nugios.Application.Interfaces;
using Nugios.Application.Services;
using Nugios.Infrastructure.Database;
using Nugios.Infrastructure.Repositories;

namespace Nugios.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOpenApi();

            services.AddDbContext<BookingDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    sql => sql.EnableRetryOnFailure())
                .UseSeeding((context, _) => BookingDbSeeder.Seed(context))
                .UseAsyncSeeding((context, _, cancellationToken) => BookingDbSeeder.SeedAsync(context, cancellationToken)));

            services.AddScoped<IBookingRepository, BookingRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IBookingService, BookingService>();

            return services;
        }
    }
}
