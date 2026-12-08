using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using ParkingAPI.Models;
using ParkingAPI.Repositories;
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

        public Parking? Add(string licensePlate, byte[]? entryImage, string? entryImageContentType)
        {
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

                    var json = response2.Content.ReadAsStringAsync().Result;
                    var vehicle = JsonConvert.DeserializeObject<VehicleResponse>(json);

                    var parking = new Parking
                    {
                        EntryTime = DateTime.UtcNow,
                        Status = ParkedStatus.Active,
                        EntryImage = entryImage,
                        EntryImageContentType = entryImageContentType,

                        Car = new Car
                        {
                            LicensePlate = licensePlate,

                            Variant = new Variant
                            {
                                Name = vehicle!.Variant,

                                Model = new Model
                                {
                                    Name = vehicle.Model,

                                    Make = new Make
                                    {
                                        Name = vehicle.Make
                                    }
                                }
                            },

                            Color = new Color
                            {
                                Name = vehicle.Color
                            },

                            ChassisType = new ChassisType
                            {
                                Name = vehicle.ChassisType
                            }
                        }
                    };
                    var checkDublicateParking = _repository.GetActiveParkingByLicensePlate(licensePlate);
                    if (checkDublicateParking?.Status == ParkedStatus.Active)
                    {
                        return null;
                    }
                    _repository.Add(parking);
                    return parking;
                }
            }
            return null;
        }
        public Parking? Update(string licensePlate)
        {
            var parking = _repository.GetActiveParkingByLicensePlate(licensePlate);
            if (parking != null)
            {
                parking.ExitTime = DateTime.UtcNow;
                parking.Status = ParkedStatus.NotActive;
                _repository.UpdateExitTime(parking);
                return parking;
            }
            return null;
        }
        public Parking? GetActiveParkingByLicensePlate(string licensePlate)
        {
            return _repository.GetActiveParkingByLicensePlate(licensePlate);
        }
        public IEnumerable<Parking> GetAllParkings()
        {
            return _repository.GetAllParkings();
        }
    }

    // DTO class to hold the response from the MotorAPI
    public class VehicleResponse
    {
        [JsonProperty("make")]
        public string Make { get; set; } = string.Empty;

        [JsonProperty("model")]
        public string Model { get; set; } = string.Empty;

        [JsonProperty("variant")]
        public string Variant { get; set; } = string.Empty;

        [JsonProperty("color")]
        public string Color { get; set; } = string.Empty;

        [JsonProperty("chassis_type")]
        public string ChassisType { get; set; } = string.Empty;
    }
}

