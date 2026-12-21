using Nugios.Api.Extensions;
using Nugios.Api.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddServices(builder.Configuration);

var app = builder.Build();

app.UseMiddleware<RequestLoggingMiddleware>();

app.UseRequestLocalization(opt => opt
    .SetDefaultCulture("en-US")
    .AddSupportedCultures("en-US", "ka-GE")
    .AddSupportedUICultures("en-US", "ka-GE"));


app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Nugios Booking API"));
}

app.UseRateLimiter();

app.UseStatusCodePages();
app.UseHttpsRedirection();

app.MapEndpoints();


app.Run();
