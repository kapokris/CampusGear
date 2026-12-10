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

        // The website calls this when a new student registers.
        // Email and student number must both be unique.
        public async Task<ServiceResult<UserDto>> CreateUserAsync(CreateUserRequest request)
        {
            string email = request.Email.Trim();
            string normalizedEmail = email.ToLower();
            string studentNumber = request.StudentNumber.Trim();

            if (await _db.Users.AnyAsync(u => u.Email.ToLower() == normalizedEmail))
                return ServiceResult<UserDto>.Conflict("A student with this email already exists.");

            if (await _db.Users.AnyAsync(u => u.StudentNumber == studentNumber))
                return ServiceResult<UserDto>.Conflict("This student number is already registered.");

            var user = new User
            {
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Email = email,
                StudentNumber = studentNumber
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return ServiceResult<UserDto>.Ok(new UserDto
            {
                UserId = user.UserId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                StudentNumber = user.StudentNumber
            });
        }
    }
}
