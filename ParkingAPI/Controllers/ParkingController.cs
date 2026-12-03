using Microsoft.AspNetCore.Mvc;
using ParkingAPI.Models;
using ParkingAPI.Services;

namespace ParkingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ParkingController : ControllerBase
    {
        private readonly ParkingService _parkingService;

        
        public ParkingController(ParkingService parkingService)
        {
            _parkingService = parkingService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(Parking), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public IActionResult Post([FromQuery] string licensePlate, IFormFile? image = null)
        {
            byte[]? bytes = null;
            string? contentType = null;

            if (image is { Length: > 0 })
            {
                if (image.ContentType != "image/jpeg")
                    return BadRequest("Kun JPEG er tilladt.");
                if (image.Length > 2 * 1024 * 1024)
                    return BadRequest("Billedet er for stort (maks 2 MB).");

                using var ms = new MemoryStream();
                image.CopyTo(ms);
                bytes = ms.ToArray();
                contentType = image.ContentType;
            }

            var parking = _parkingService.Add(licensePlate, bytes, contentType);
            if (parking == null)
                return NotFound();

            return Ok(parking);
        }

    }
}
 