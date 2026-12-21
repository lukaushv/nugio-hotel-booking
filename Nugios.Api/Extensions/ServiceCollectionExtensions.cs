using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Nugios.Api.Middlewares;
using Nugios.Api.Options;
using Nugios.Application.Constants;
using Nugios.Application.Interfaces;
using Nugios.Application.Localization;
using Nugios.Application.Options;
using Nugios.Application.Services;
using Nugios.Infrastructure.Database;
using Nugios.Infrastructure.Repositories;
using System.Globalization;
using System.Threading.RateLimiting;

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

            services.AddOptions<RateLimitingOptions>()
                .Bind(configuration.GetSection("RateLimiting"))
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

            services.AddRateLimiter(opt =>
            {
                opt.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                opt.AddPolicy(RateLimitingOptions.PolicyName, context =>
                {
                    var limits = context.RequestServices
                        .GetRequiredService<IOptions<RateLimitingOptions>>().Value;

                    return RateLimitPartition.GetFixedWindowLimiter(
                        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = limits.PermitLimit,
                            Window = TimeSpan.FromSeconds(limits.WindowSeconds),
                            QueueLimit = 0
                        });
                });

                opt.OnRejected = async (context, cancellationToken) =>
                {
                    var httpContext = context.HttpContext;

                    if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                        httpContext.Response.Headers.RetryAfter = ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString(CultureInfo.InvariantCulture);

                    var localizer = httpContext.RequestServices.GetRequiredService<IStringLocalizer<ErrorMessages>>();

                    var problemDetails = new ProblemDetails
                    {
                        Status = StatusCodes.Status429TooManyRequests,
                        Title = localizer[ErrorCodes.TooManyRequests]
                    };
                    problemDetails.Extensions["code"] = ErrorCodes.TooManyRequests;

                    await httpContext.RequestServices
                        .GetRequiredService<IProblemDetailsService>()
                        .WriteAsync(new ProblemDetailsContext
                        {
                            HttpContext = httpContext,
                            ProblemDetails = problemDetails
                        });
                };
            });

            return services;
        }
    }
}
