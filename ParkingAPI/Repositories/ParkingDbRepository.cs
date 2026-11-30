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
            var parkings = _context.Parkings.ToList();
            _context.SaveChanges();
            return parkings;
        }

        public Parking Add(Parking parking)
        {
            _context.Parkings.Add(parking);
            _context.SaveChanges();
            return parking;
        }
    }
}
