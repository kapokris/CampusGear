using CampusGear.Web.Models;

namespace CampusGear.Web.Services
{
    public class UserApiService : IUserApiService
    {
        private readonly HttpClient _httpClient;

        // HttpClient is injected by AddHttpClient<IUserApiService, UserApiService>() in Program.cs
        public UserApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // POST api/Users   body: { firstName, lastName, email, studentNumber }
        public async Task<BookingApiResult> CreateUserAsync(UserCreateDto user)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/Users", user);

                if (response.IsSuccessStatusCode)
                    return BookingApiResult.Ok();

                string message = await ApiErrorReader.ReadAsync(
                    response, "The student record could not be created.");

                return BookingApiResult.Fail(message);
            }
            catch (HttpRequestException)
            {
                return BookingApiResult.Fail("Could not reach the CampusGear API. Please try again later.");
            }
            catch (TaskCanceledException)
            {
                return BookingApiResult.Fail("The CampusGear API took too long to answer. Please try again.");
            }
        }
    }
}
