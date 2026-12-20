using Microsoft.EntityFrameworkCore;
using Nugios.Api.Middlewares;
using Nugios.Application.Constants;
using Nugios.Application.Interfaces;
using Nugios.Application.Options;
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

            services.AddOptions<BookingLimits>()
                .Bind(configuration.GetSection("BookingLimits"))
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddScoped<IBookingRepository, BookingRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IBookingService, BookingService>();

            services.AddProblemDetails(opt => opt.CustomizeProblemDetails = context =>
            {
                if (context.ProblemDetails is HttpValidationProblemDetails)
                {
                    context.ProblemDetails.Extensions["code"] = ErrorCodes.ValidationFailed;
                }
            });

            services.AddExceptionHandler<GlobalExceptionHandler>();

            services.AddValidation();
            services.Configure<RouteHandlerOptions>(opt => opt.ThrowOnBadRequest = true);

            services.AddLocalization();

            return services;
        }
    }
}
