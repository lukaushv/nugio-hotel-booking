using Microsoft.AspNetCore.Mvc;
using Nugios.Legacy.Api.Services;

namespace Nugios.Legacy.Api.Controllers;

[ApiController]
[Route("api/hotels")]
public class HotelsController(BookingService service) : ControllerBase
{
    [HttpGet("{hotelId:int}/availability")]
    public IActionResult GetAvailability(int hotelId, DateOnly checkIn,
        DateOnly checkOut, int quantity = 1)
    {
        return Ok(service.GetAvailability(hotelId, checkIn, checkOut, quantity));
    }
}
