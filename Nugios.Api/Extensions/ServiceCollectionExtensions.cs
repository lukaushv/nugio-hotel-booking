using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Nugios.Api.Middlewares;
using Nugios.Application.Constants;
using Nugios.Application.Interfaces;
using Nugios.Application.Localization;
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

            services.AddHealthChecks()
                .AddDbContextCheck<BookingDbContext>();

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
                    var localizer = context.HttpContext.RequestServices
                    .GetRequiredService<IStringLocalizer<ErrorMessages>>();

                    context.ProblemDetails.Title = localizer[ErrorCodes.ValidationFailed];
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
