using CampusGear.Api.Dtos;
using CampusGear.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CampusGear.Api.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _users;

        public UsersController(IUserService users)
        {
            _users = users;
        }

        // GET api/users?email=student@campus.ca
        [HttpGet]
        public async Task<ActionResult<UserDto>> GetUserByEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return BadRequest("Email is required.");

            var user = await _users.GetUserByEmailAsync(email);
            if (user == null)
                return NotFound($"No student found with email {email}.");

            return user;
        }
    }
}
