using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using ParkingAPI.Data;
using ParkingAPI.Models;
using ParkingAPI.Repositories;
using ParkingAPI.Services;


namespace ParkingTests
{
    [TestClass]
    public sealed class ParkingTests
    {
        private ParkingDbContext _context;
        private IConfiguration _configuration;
        [TestInitialize]
        public void Initialize()
        {
            var options = new DbContextOptionsBuilder<ParkingDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new ParkingDbContext(options);
            _configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();
        }

        [TestCleanup]
        public void Cleanup()
        {
            _context.Dispose();
        }

        [TestMethod]
        public void AddParking_ShouldAddParkingToDatabase_ReturnObject()
        {
            // Arrange
            var parking = new Parking
            {
                EntryTime = DateTime.Now,
                ExitTime = null,
                Car = new Car
                {
                    LicensePlate = "ABC123",
                    ColorId = 1,
                    ChassisTypeId = 1,
                    VariantId = 1
                },
            };

            // Act
            var repositoryDB = new ParkingDbRepository(_context);
            var result = repositoryDB.Add(parking);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(parking.Id, result.Id);
        }

        [TestMethod]
        public void UpdateExitTime_ShouldUpdateExitTimeInDatabase_ReturnObject()
        {
            // Arrange
            var parking = new Parking
            {
                EntryTime = DateTime.Now,
                ExitTime = null,
                Car = new Car
                {
                    LicensePlate = "ABC123",
                    ColorId = 1,
                    ChassisTypeId = 1,
                    VariantId = 1
                },
            };
            var repositoryDB = new ParkingDbRepository(_context);
            repositoryDB.Add(parking);
            // Act
            var parkingService = new ParkingService(repositoryDB, _configuration);
            parkingService.Update(parking.Car.LicensePlate);

            // Assert
            var updatedParking = _context.Parkings.Find(parking.Id);
            Assert.IsNotNull(updatedParking.ExitTime);
        }
    }
}