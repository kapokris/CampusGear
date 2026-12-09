using CampusGear.Api.Dtos;
using CampusGear.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusGear.Api.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _db;

        public UserService(AppDbContext db)
        {
            _db = db;
        }

        // The website calls this after login to find the student's UserId from their email.
        public async Task<UserDto?> GetUserByEmailAsync(string email)
        {
            string normalized = email.Trim().ToLower();

            return await _db.Users
                .Where(u => u.Email.ToLower() == normalized)
                .Select(u => new UserDto
                {
                    UserId = u.UserId,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    StudentNumber = u.StudentNumber
                })
                .FirstOrDefaultAsync();
        }
    }
}
