using Microsoft.AspNetCore.Mvc;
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

        [HttpPost]
        [ProducesResponseType(typeof(string), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Post(string licensePlate)
        {
            var parking = _parkingService.Add(licensePlate);
            if (parking != null)
            {
                await _hub.Clients.All.SendAsync("ReceiveNotification", $"New parking added for license plate: {licensePlate}");
                return Ok(parking);
            }
            return BadRequest("Parking already exists or failed to add. Check and add manually.");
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
 