using System.Diagnostics;

namespace Nugios.Api.Middlewares
{
    public class RequestLoggingMiddleware(RequestDelegate next,
        ILogger<RequestLoggingMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            var start = Stopwatch.GetTimestamp();

            try
            {
                await next(context);
            }
            finally
            {
                logger.LogInformation(
                    "{Method} {Path} response {StatusCode} in {DurationMs} ms, TraceId: {TraceId}",
                    context.Request.Method,
                    context.Request.Path,
                    context.Response.StatusCode,
                    Stopwatch.GetElapsedTime(start).TotalMilliseconds,
                    Activity.Current?.Id ?? context.TraceIdentifier);
            }
        }
    }
}
