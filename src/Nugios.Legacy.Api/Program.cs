using Nugios.Legacy.Api.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddScoped<BookingService>();

var app = builder.Build();
app.MapControllers();
app.Run();
