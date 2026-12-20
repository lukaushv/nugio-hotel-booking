using Nugios.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddServices(builder.Configuration);

var app = builder.Build();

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

app.UseStatusCodePages();
app.UseHttpsRedirection();
app.MapEndpoints();

app.Run();
