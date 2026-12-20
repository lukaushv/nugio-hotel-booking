using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Nugios.Application.Exceptions;

namespace Nugios.Api.Middlewares
{
    public class GlobalExceptionHandler(IProblemDetailsService problemDetailsService,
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

            var problemDetails = new ProblemDetails
            {
                Status = status,
                Title = exception is BusinessException ? exception.Message
                    : status == StatusCodes.Status500InternalServerError ? "An unexpected error occurred."
                    : "The request is invalid."
            };


            problemDetails.Extensions["code"] = exception is BusinessException business ? business.Code 
                : status == StatusCodes.Status500InternalServerError ? "INTERNAL_ERROR"
                : "INVALID_REQUEST";
        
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
