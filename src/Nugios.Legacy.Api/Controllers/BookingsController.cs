using Microsoft.AspNetCore.Mvc;
using Nugios.Legacy.Api.Models;
using Nugios.Legacy.Api.Services;

namespace Nugios.Legacy.Api.Controllers;

[ApiController]
[Route("api/bookings")]
public class BookingsController(BookingService service) : ControllerBase
{
    [HttpPost]
    public IActionResult Create(CreateBookingRequest request)
    {
        return Ok(service.CreateBooking(request));
    }

    [HttpGet("{id:int}")]
    public IActionResult Get(int id)
    {
        var booking = service.GetBooking(id);
        if (booking == null)
            return Ok(new { message = "Booking not found" });

        return Ok(booking);
    }
}
