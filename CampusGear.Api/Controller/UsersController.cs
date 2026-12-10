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

        // POST api/users   body: { "firstName", "lastName", "email", "studentNumber" }
        // Called by the website when a new student registers.
        [HttpPost]
        public async Task<ActionResult<UserDto>> CreateUser(CreateUserRequest request)
        {
            var result = await _users.CreateUserAsync(request);
            if (!result.Succeeded)
                return result.Status == ServiceStatus.Conflict
                    ? Conflict(result.Error)
                    : BadRequest(result.Error);

            return CreatedAtAction(nameof(GetUserByEmail), new { email = result.Value!.Email }, result.Value);
        }
    }
}
