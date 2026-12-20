using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Nugios.Application.Exceptions;
using Nugios.Application.Localization;

namespace Nugios.Api.Middlewares
{
    public class GlobalExceptionHandler(IProblemDetailsService problemDetailsService,
        IStringLocalizer<ErrorMessage> localizer,
        ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var status = exception switch
            {
                InsufficientAvailabilityException => StatusCodes.Status409Conflict,
                BadHttpRequestException => StatusCodes.Status400BadRequest,
                BusinessException => StatusCodes.Status404NotFound,
                _ => StatusCodes.Status500InternalServerError
            };


            if (status == StatusCodes.Status500InternalServerError)
                logger.LogError(exception, "Unhandled exception.");
            else
                logger.LogWarning(exception, "Request failed with {Status}: {Message}", status, exception.Message);

            var code = exception is BusinessException business ? business.Code
                : status == StatusCodes.Status500InternalServerError ? "INTERNAL_ERROR"
                : "INVALID_REQUEST";

            var problemDetails = new ProblemDetails
            {
                Status = status,
                Title = localizer[code]
            };


            problemDetails.Extensions["code"] = code;
        
            httpContext.Response.StatusCode = status;

            return await problemDetailsService.TryWriteAsync(
                new ProblemDetailsContext
                {
                    HttpContext = httpContext,
                    ProblemDetails = problemDetails
                }
                );

        }
    }
}
