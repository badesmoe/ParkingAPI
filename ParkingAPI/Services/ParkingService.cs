using ParkingAPI.Repositories;
using ParkingAPI.Models;
using System.Text.Json;
namespace ParkingAPI.Services
{
    public class ParkingService
    {
        private readonly IConfiguration _configuration;
        private readonly ParkingDbRepository _repository;
        public ParkingService(ParkingDbRepository repository, IConfiguration configuration)
        {
            _repository = repository;
            _configuration = configuration;
        }
        public Parking? Add(string licensePlate)
        {
            //var url = $"https://v1.motorapi.dk/vehicles/{licensePlate}";

            var searchUrl = $"https://v1.motorapi.dk/vehicles/_search?registration_number={licensePlate}";
            var client = new HttpClient();
            var apiToken = _configuration["MOTORAPI_KEY"];
            client.DefaultRequestHeaders.Add("X-AUTH-TOKEN", $"{apiToken}");
            var response = client.GetAsync(searchUrl).Result;
            if (response.IsSuccessStatusCode)
            {
                var getUrl = $"https://v1.motorapi.dk/vehicles/{licensePlate}";
                var response2 = client.GetAsync(getUrl).Result;
                if (response2.IsSuccessStatusCode)
                {
                    var parking = new Parking
                    {
                        EntryTime = DateTime.Now,
                        Status = ParkedStatus.Active,
                        Car = JsonSerializer.Deserialize<Car>(response2.Content.ReadAsStringAsync().Result)!
                    };
                    _repository.Add(parking);
                    return parking;
                }
            }
            return null;
        }

        
    }
}

