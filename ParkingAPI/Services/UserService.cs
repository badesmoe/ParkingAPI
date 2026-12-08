using ParkingAPI.Repositories;
using ParkingAPI.Models;
using Microsoft.AspNetCore.Identity;

namespace ParkingAPI.Services
{
    public class UserService
    {
        private readonly UserDbRepository _repo;
        public UserService(UserDbRepository repo)
        {
            _repo = repo;
        }

        public User? VerifyUser(string username, string password)
        {
            var user = _repo.VerifyUser(username);
            if (user != null)
            {
                var passwordHasher = new PasswordHasher<User>();
                var verificationResult = passwordHasher.VerifyHashedPassword(user, user.Password, password);
                if (verificationResult == PasswordVerificationResult.Success)
                {
                    return user;
                }
            }
            return null;
        }
    }
}
