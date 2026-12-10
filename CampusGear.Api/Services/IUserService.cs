using CampusGear.Api.Dtos;

namespace CampusGear.Api.Services
{
    public interface IUserService
    {
        Task<UserDto?> GetUserByEmailAsync(string email);
        Task<ServiceResult<UserDto>> CreateUserAsync(CreateUserRequest request);
    }
}
