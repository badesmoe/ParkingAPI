using ParkingAPI.Repositories;
using ParkingAPI.Models;
using System.Text.Json;
namespace ParkingAPI.Services
{
    public class ParkingService
    {
        private readonly ParkingDbRepository _repository;
        public ParkingService(ParkingDbRepository repository)
        {
            _repository = repository;
        }
        public void Add(string licensePlate)
        {
            //var url = $"https://v1.motorapi.dk/vehicles/{licensePlate}";

            var searchUrl = $"https://v1.motorapi.dk/vehicles/_search?registration_number={licensePlate}";
            var client = new HttpClient();
            var response = client.GetAsync(searchUrl).Result;
            if (response.IsSuccessStatusCode)
            {
                var getUrl = $"https://v1.motorapi.dk/vehicles/{licensePlate}";
                var apiToken = "xuk4s6sw0zqnyg869v70ny61x3oetrdi";
                client.DefaultRequestHeaders.Add("X-AUTH-TOKEN", $"{apiToken}");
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
                }
            }
        }

        
    }
}

