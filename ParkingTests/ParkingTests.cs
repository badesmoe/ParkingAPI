using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using ParkingAPI.Data;
using ParkingAPI.Models;
using ParkingAPI.Repositories;
using ParkingAPI.Services;
using System.Diagnostics.CodeAnalysis;


namespace ParkingTests
{
    [ExcludeFromCodeCoverage]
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
        public void AddParking_ShouldNotAddParkingToDatabase_ReturnNull()
        {
            // Arrange
            var parking = new Parking
            {
                EntryTime = DateTime.Now,
                ExitTime = null,
                Car = null,
            };
            // Act
            var repositoryDB = new ParkingDbRepository(_context);
            var result = repositoryDB.Add(parking);
            // Assert
            Assert.IsNull(result);
        }

        [TestMethod]
        public void GetAllParkings_ShouldReturnAllParkingsFromDatabase_ReturnList()
        {
            // Arrange
            var parking1 = new Parking
            {
                EntryTime = DateTime.Now,
                ExitTime = null,
                Car = new Car
                {
                    LicensePlate = "ABC123",
                    ColorId = 1,
                    Color = new Color { Name = "Red" },
                    ChassisTypeId = 1,
                    ChassisType = new ChassisType { Name = "Sedan" },
                    VariantId = 1,
                    Variant = new Variant
                    {
                        Name = "Variant1",
                        ModelId = 1,
                        Model = new Model
                        {
                            Name = "Model1",
                            MakeId = 1,
                            Make = new Make { Name = "Make1" }
                        }
                    }

                },
            };

            _context.Parkings.Add(parking1);
            _context.SaveChanges();
            // Act
            var repositoryDB = new ParkingDbRepository(_context);
            var result = repositoryDB.GetAllParkings();
            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count());
        }

        [TestMethod]
        public void UpdateExitTime_ShouldUpdateExitTimeInDatabase_ReturnObject()
        {
            // Arrange
            var parking = new Parking
            {
                EntryTime = DateTime.Now,
                ExitTime = null,
                Status = ParkedStatus.Active,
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

        [TestMethod]
        public void UpdateExitTime_ShouldNotUpdateExitTimeInDatabase_ReturnNull()
        {
            // Arrange
            var parking = new Parking
            {
                EntryTime = DateTime.Now,
                ExitTime = null,
                Status = ParkedStatus.Active,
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
            var result = parkingService.Update("XYZ789");
            // Assert
            Assert.IsNull(result);
        }

        [TestMethod]
        public void UpdateExitTime_ShouldNotUpdateExitTimeInDatabase_ReturnNull_WhenParkingIsNull()
        {
            // Arrange
            Parking parking = null;
            var repositoryDB = new ParkingDbRepository(_context);
            // Act
            var result = repositoryDB.UpdateExitTime(parking);
            // Assert
            Assert.IsNull(result);
        }

        [TestMethod]
        public void GetNotActiveParkingByLicensePlate_ShouldReturnParkingFromDatabase_ReturnObject()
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
            var result = repositoryDB.GetNotActiveParkingByLicensePlate(parking.Car.LicensePlate);
            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(parking.Id, result.Id);
        }

        [TestMethod]
        public void GetActiveParkingByLicensePlate_ShouldReturnParkingFromDatabase_ReturnObject()
        {
            // Arrange
            var parking = new Parking
            {
                EntryTime = DateTime.Now,
                ExitTime = null,
                Status = ParkedStatus.Active,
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
            var result = repositoryDB.GetActiveParkingByLicensePlate(parking.Car.LicensePlate);
            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(parking.Id, result.Id);
        }

        [TestMethod]
        public void GetParkingsByLicensePlate_ShouldReturnParkingsFromDatabase_ReturnList()
        {
            // Arrange
            var parking1 = new Parking
            {
                EntryTime = DateTime.Now,
                ExitTime = null,
                Status = ParkedStatus.Active,
                Car = new Car
                {
                    LicensePlate = "ABC123",
                    ColorId = 1,
                    ChassisTypeId = 1,
                    VariantId = 1
                },
            };
            var parking2 = new Parking
            {
                EntryTime = DateTime.Now.AddHours(-2),
                ExitTime = DateTime.Now.AddHours(-1),
                Status = ParkedStatus.NotActive,
                Car = new Car
                {
                    LicensePlate = "ABC123",
                    ColorId = 1,
                    ChassisTypeId = 1,
                    VariantId = 1
                },
            };
            var repositoryDB = new ParkingDbRepository(_context);
            repositoryDB.Add(parking1);
            repositoryDB.Add(parking2);
            // Act
            var result = repositoryDB.GetParkingsByLicensePlate(parking1.Car.LicensePlate);
            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Count());
        }

        [TestMethod]
        public void Add_ShouldResolveAllEntities_WhenAddingParking()
        {
            // Arrange
            string colorName = "Red";
            string chassisTypeName = "Hatchback";
            string makeName = "Volkswagen";
            string modelName = "Golf";
            string variantName = "GTI";


            var parking = new Parking
            {
                EntryTime = DateTime.Now,
                Car = new Car
                {
                    LicensePlate = " ABC123 ",
                    Color = new Color { Name = colorName },
                    ChassisType = new ChassisType { Name = chassisTypeName },
                    Variant = new Variant
                    {
                        Name = variantName,
                        Model = new Model
                        {
                            Name = modelName,
                            Make = new Make { Name = makeName }
                        }
                    }
                }
            };

            var repository = new ParkingDbRepository(_context);

            // Act
            var result = repository.Add(parking);

            // Assert
            Assert.IsNotNull(result);

            // ResolveCar
            Assert.AreEqual("ABC123", result.Car.LicensePlate);
            Assert.AreEqual(1, _context.Cars.Count());

            // ResolveColor
            Assert.AreEqual(colorName, result.Car.Color.Name);
            Assert.AreEqual(1, result.Car.Color.Id);

            // ResolveChassisType
            Assert.AreEqual(chassisTypeName, result.Car.ChassisType.Name);
            Assert.AreEqual(1, result.Car.ChassisType.Id);

            // ResolveMake
            Assert.AreEqual(makeName, result.Car.Variant.Model.Make.Name);
            Assert.AreEqual(1, result.Car.Variant.Model.Make.Id);

            // ResolveModel
            Assert.AreEqual(modelName, result.Car.Variant.Model.Name);
            Assert.AreEqual(1, result.Car.Variant.Model.Id);

            // ResolveVariant
            Assert.AreEqual(variantName, result.Car.Variant.Name);
            Assert.AreEqual(1, result.Car.Variant.Id);
        }

        [TestMethod]
        public void ParkingService_Add_ShouldAddParking()
        {
            // Arrange
            var parking = new Parking
            {
                Id = 1,
                EntryTime = DateTime.Now,
                Car = new Car
                {
                    LicensePlate = "DV78572",
                    Color = new Color { Name = "Red" },
                    ChassisType = new ChassisType { Name = "Hatchback" },
                    Variant = new Variant
                    {
                        Name = "GTI",
                        Model = new Model
                        {
                            Name = "Golf",
                            Make = new Make { Name = "Volkswagen" }
                        }
                    }
                }
            };
            var repositoryDB = new ParkingDbRepository(_context);
            var parkingService = new ParkingService(repositoryDB, _configuration);
            byte[] imageBytes = new byte[] { 0xFF, 0xD8, 0xFF }; // Example image bytes (JPEG header)
            // Act
            var result = parkingService.Add(parking.Car.LicensePlate, imageBytes, "image.jpg");
            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(parking.Id, result.Id);
        }

        [TestMethod]
        public void ParkingService_Add_ShouldNotAddParking_WhenLicensePlateIsNull()
        {
            // Arrange
            var parking = new Parking
            {
                EntryTime = DateTime.Now,
                Car = new Car
                {
                    LicensePlate = null,
                    Color = new Color { Name = "Red" },
                    ChassisType = new ChassisType { Name = "Hatchback" },
                    Variant = new Variant
                    {
                        Name = "GTI",
                        Model = new Model
                        {
                            Name = "Golf",
                            Make = new Make { Name = "Volkswagen" }
                        }
                    }
                }
            };
            var repositoryDB = new ParkingDbRepository(_context);
            var parkingService = new ParkingService(repositoryDB, _configuration);
            byte[] imageBytes = new byte[] { 0xFF, 0xD8, 0xFF }; // Example image bytes (JPEG header)
            // Act
            var result = parkingService.Add(parking.Car.LicensePlate, imageBytes, "image.jpg");
            // Assert
            Assert.IsNull(result);
        }

        [TestMethod]
        public void ParkingService_Add_ShouldReturnNull_WhenDuplicateActiveParkingExists()
        {
            // Arrange
            var parking = new Parking
            {
                EntryTime = DateTime.Now,
                Status = ParkedStatus.Active,
                Car = new Car
                {
                    LicensePlate = "DV78572",
                    Color = new Color { Name = "Red" },
                    ChassisType = new ChassisType { Name = "Hatchback" },
                    Variant = new Variant
                    {
                        Name = "GTI",
                        Model = new Model
                        {
                            Name = "Golf",
                            Make = new Make { Name = "Volkswagen" }
                        }
                    }
                }
            };
            var repositoryDB = new ParkingDbRepository(_context);
            repositoryDB.Add(parking); // Add the initial active parking
            var parkingService = new ParkingService(repositoryDB, _configuration);
            byte[] imageBytes = new byte[] { 0xFF, 0xD8, 0xFF }; // Example image bytes (JPEG header)
            // Act
            var result = parkingService.Add(parking.Car.LicensePlate, imageBytes, "image.jpg");
            // Assert
            Assert.IsNull(result); // Should return null due to duplicate active parking
        }

        [TestMethod]
        public void ParkingService_GetActiveParkingByLicensePlate_ShouldReturnActiveParking()
        {
            // Arrange
            var parking = new Parking
            {
                EntryTime = DateTime.Now,
                Status = ParkedStatus.Active,
                Car = new Car
                {
                    LicensePlate = "AB12345",
                    Color = new Color { Name = "Red" },
                    ChassisType = new ChassisType { Name = "Hatchback" },
                    Variant = new Variant
                    {
                        Name = "GTI",
                        Model = new Model
                        {
                            Name = "Golf",
                            Make = new Make { Name = "Volkswagen" }
                        }
                    }
                }
            };
            var repositoryDB = new ParkingDbRepository(_context);
            repositoryDB.Add(parking); // Add the initial active parking
            var parkingService = new ParkingService(repositoryDB, _configuration);
            // Act
            var result = parkingService.GetActiveParkingByLicensePlate(parking.Car.LicensePlate);
            // Assert
            Assert.IsNotNull(result); // Should return the active parking
            Assert.AreEqual(parking.Id, result.Id);
        }

        [TestMethod]
        public void ParkingService_GetAllParkings_ShouldReturnAllParkings()
        {
            // Arrange
            var parking1 = new Parking
            {
                EntryTime = DateTime.Now,
                Status = ParkedStatus.Active,
                Car = new Car
                {
                    LicensePlate = "AB12345",
                    Color = new Color { Name = "Red" },
                    ChassisType = new ChassisType { Name = "Hatchback" },
                    Variant = new Variant
                    {
                        Name = "GTI",
                        Model = new Model
                        {
                            Name = "Golf",
                            Make = new Make { Name = "Volkswagen" }
                        }
                    }
                }
            };
            var parking2 = new Parking
            {
                EntryTime = DateTime.Now.AddHours(-2),
                ExitTime = DateTime.Now.AddHours(-1),
                Status = ParkedStatus.NotActive,
                Car = new Car
                {
                    LicensePlate = "CD67890",
                    Color = new Color { Name = "Blue" },
                    ChassisType = new ChassisType { Name = "Sedan" },
                    Variant = new Variant
                    {
                        Name = "SE",
                        Model = new Model
                        {
                            Name = "Camry",
                            Make = new Make { Name = "Toyota" }
                        }
                    }
                }
            };
            var repositoryDB = new ParkingDbRepository(_context);
            repositoryDB.Add(parking1);
            repositoryDB.Add(parking2);
            var parkingService = new ParkingService(repositoryDB, _configuration);
            // Act
            var result = parkingService.GetAllParkings();
            // Assert
            Assert.IsNotNull(result); // Should return all parkings
            Assert.AreEqual(2, result.Count());
        }
    }
}