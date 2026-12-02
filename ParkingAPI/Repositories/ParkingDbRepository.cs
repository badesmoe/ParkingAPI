using Microsoft.EntityFrameworkCore;
using ParkingAPI.Data;
using ParkingAPI.Models;
using ParkingAPI.Services;

namespace ParkingAPI.Repositories
{
    public class ParkingDbRepository
    {
        private readonly ParkingDbContext _context;
        public ParkingDbRepository(ParkingDbContext context)
        {
            _context = context;
        }
        public IEnumerable<Parking> GetAllParkings()
        {
            var parkings = _context.Parkings.Include(p => p.Car.Variant.Model.Make)
                                            .Include(v => v.Car.Color)
                                            .Include(c => c.Car.ChassisType)
                                            .ToList();
            return parkings;
        }

        public Parking? GetActiveParkingByLicensePlate(string licensePlate)
        {
            var parking = _context.Parkings.Where(s => s.Status == ParkedStatus.Active)
                                            .FirstOrDefault(p => p.Car.LicensePlate == licensePlate);
            return parking;
        }
        public Parking? GetNotActiveParkingByLicensePlate(string licensePlate)
        {
            var parking = _context.Parkings.Where(s => s.Status == ParkedStatus.NotActive)
                                            .FirstOrDefault(p => p.Car.LicensePlate == licensePlate);
            return parking;
        }
        public IEnumerable<Parking>? GetParkingsByLicensePlate(string licensePlate)
        {
            var parkings = _context.Parkings.Where(p => p.Car.LicensePlate == licensePlate).ToList();
            return parkings;
        }

        public Parking? Add(Parking parking)
        {
            if (parking.Car != null)
            {
                parking.Car = ResolveCar(parking.Car);
                _context.Parkings.Add(parking);
                _context.SaveChanges();
                return parking;
            }
            return null;
        }

        public Parking? UpdateExitTime(Parking parking)
        {
            if (parking != null)
            {
                _context.Update(parking);
                _context.SaveChanges();
                return parking;
            }
            return null;
        }
        #region ResolveMetoder
        // Genbruger eksisterende rækker i stedet for at oprette dubletter
        private Car ResolveCar(Car car)
        {
            var licensePlate = car.LicensePlate.Trim();
            var existingCar = _context.Cars.FirstOrDefault(c => c.LicensePlate == licensePlate);
            if (existingCar != null)
            {
                return existingCar;
            }

            car.LicensePlate = licensePlate;

            if (car.Color != null)
            {
                car.Color = ResolveColor(car.Color);
            }
            if (car.ChassisType != null)
            {
                car.ChassisType = ResolveChassisType(car.ChassisType);
            }
            if (car.Variant != null)
            {
                car.Variant = ResolveVariant(car.Variant);
            }

            return car;
        }

        private Color ResolveColor(Color color)
        {
            var name = color.Name.Trim();
            var existing = _context.Set<Color>().FirstOrDefault(c => c.Name == name);
            if (existing != null) return existing;

            color.Name = name;
            return color;
        }

        private ChassisType ResolveChassisType(ChassisType chassisType)
        {
            var name = chassisType.Name.Trim();
            var existing = _context.Set<ChassisType>().FirstOrDefault(c => c.Name == name);
            if (existing != null) return existing;

            chassisType.Name = name;
            return chassisType;
        }

        private Make ResolveMake(Make make)
        {
            var name = make.Name.Trim();
            var existing = _context.Set<Make>().FirstOrDefault(m => m.Name == name);
            if (existing != null) return existing;

            make.Name = name;
            return make;
        }

        private Model ResolveModel(Model model)
        {
            var name = model.Name.Trim();
            var make = ResolveMake(model.Make);

            if (make.Id != 0)
            {
                var existing = _context.Set<Model>()
                    .FirstOrDefault(m => m.MakeId == make.Id && m.Name == name);
                if (existing != null) return existing;
            }

            model.Name = name;
            model.Make = make;
            return model;
        }

        private Variant ResolveVariant(Variant variant)
        {
            var name = variant.Name.Trim();
            var model = ResolveModel(variant.Model);

            if (model.Id != 0)
            {
                var existing = _context.Set<Variant>()
                    .FirstOrDefault(v => v.ModelId == model.Id && v.Name == name);
                if (existing != null) return existing;
            }

            variant.Name = name;
            variant.Model = model;
            return variant;
        }
        #endregion
    }
}