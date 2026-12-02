using Microsoft.AspNetCore.Mvc;
using ParkingAPI.Services;
using ParkingAPI.Models;


namespace ParkingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ParkingController : ControllerBase
    {
        private readonly ParkingService _parkingService;

        //YAAY
        public ParkingController(ParkingService parkingService)
        {
            _parkingService = parkingService;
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

        [HttpPost]
        [ProducesResponseType(typeof(string), 200)]
        [ProducesResponseType(400)]
        public IActionResult Post(string licensePlate)
        {
            var parking = _parkingService.Add(licensePlate);
            if (parking != null)
            {
                return Ok(parking);
            }
            return BadRequest("Parking already exists or failed to add. Check and add manually.");
        }

        [HttpPut]
        [ProducesResponseType(typeof(string), 200)]
        [ProducesResponseType(404)]
        public IActionResult Put(string licensePlate)
        {
            var parking = _parkingService.Update(licensePlate);
            if (parking != null)
            {
                return Ok(parking);
            }
            return NotFound($"Parking with license plate '{licensePlate}' not found.");
        }

    }
}
 