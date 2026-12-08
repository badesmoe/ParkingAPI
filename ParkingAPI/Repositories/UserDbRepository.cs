using ParkingAPI.Data;
using ParkingAPI.Models;

namespace ParkingAPI.Repositories
{
    public class UserDbRepository
    {
        private readonly ParkingDbContext _context;
        public UserDbRepository(ParkingDbContext context)
        {
            _context = context;
        }

        public User? VerifyUser(string username)
        {
           return _context.User.FirstOrDefault(u => u.Name == username);
        }
    }
}
