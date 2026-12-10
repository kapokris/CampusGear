using CampusGear.Web.Models;

namespace CampusGear.Web.Services
{
    // What the register page can ask the CampusGear API to do.
    public interface IUserApiService
    {
        // POST api/Users: creates the student in the API
        Task<BookingApiResult> CreateUserAsync(UserCreateDto user);
    }
}
