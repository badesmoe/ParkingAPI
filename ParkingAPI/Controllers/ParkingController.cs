using Microsoft.AspNetCore.Mvc;
using ParkingAPI.Services;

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

        [HttpPost("{id}")]
        [ProducesResponseType(typeof(string), 200)]
        [ProducesResponseType(400)]
        public IActionResult Post(string licencePlate)
        {
            return Ok(_parkingService.Add(licencePlate));
        }

    }
}
 