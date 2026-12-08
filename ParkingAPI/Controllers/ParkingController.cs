using Microsoft.AspNetCore.Mvc;
using ParkingAPI.Models;
using ParkingAPI.Services;
using ParkingAPI.Models;
using Microsoft.AspNetCore.SignalR;
using ParkingAPI.Hubs;


namespace ParkingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ParkingController : ControllerBase
    {
        private readonly ParkingService _parkingService;
        private readonly IHubContext<NotificationHub> _hub;
        public ParkingController(ParkingService parkingService, IHubContext<NotificationHub> hub)
        {
            _parkingService = parkingService;
            _hub = hub;
        }

        /// <summary>
        /// Retrieves all parking records.
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> containing the parking records, or a bad request response if retrieval fails.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Parking>), 200)]
        [ProducesResponseType(400)]
        public IActionResult GetAll()
        {
            var parkings = _parkingService.GetAllParkings();
            if (parkings != null)
            {
                return Ok(parkings);
            }
            return BadRequest("Failed to retrieve parkings.");
        }

        /// <summary>
        /// Retrieves active parking information for a license plate.
        /// </summary>
        /// <param name="licensePlate">The license plate to search for.</param>
        /// <returns>An <see cref="OkObjectResult"/> containing the active parking information, or a <see
        /// cref="BadRequestObjectResult"/> if no active parking is found.</returns>
        [HttpGet("{licensePlate}")]
        [ProducesResponseType(typeof(Parking), 200)]
        [ProducesResponseType(400)]
        public IActionResult GetByLicensePlate(string licensePlate)
        {
            var parking = _parkingService.GetActiveParkingByLicensePlate(licensePlate);
            if (parking != null)
            {
                return Ok(parking);
            }
            return BadRequest($"No active parking found for license plate '{licensePlate}'.");
        }

        /// <summary>
        /// Adds a parking entry for the specified license plate and notifies all connected clients when successful.
        /// </summary>
        /// <param name="licensePlate">The license plate to add.</param>
        /// <returns>An <see cref="OkObjectResult"/> containing the parking entry if added; otherwise, a <see
        /// cref="BadRequestObjectResult"/>.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(Parking), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Post([FromQuery] string licensePlate, IFormFile? image = null)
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

            await _hub.Clients.All.SendAsync("ReceiveNotification", $"New parking added for license plate: {licensePlate}");
            return Ok(parking);
        }

        [HttpPost("error")]
        [ProducesResponseType(typeof(string), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> PostError(string message)
        {
            if (message != null)
            {
                await _hub.Clients.All.SendAsync("ReceiveNotification", $"Error occurred: {message}");
                return Ok(message);
            }
            return BadRequest("No error message provided.");
        }

        [HttpPut]
        [ProducesResponseType(typeof(string), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Put(string licensePlate)
        {
            var parking = _parkingService.Update(licensePlate);
            if (parking != null)
            {
                await _hub.Clients.All.SendAsync("ReceiveNotification", $"Parking ended for license plate: {licensePlate}");
                return Ok(parking);
            }
            return NotFound($"Parking with license plate '{licensePlate}' not found.");
        }

    }
}
 