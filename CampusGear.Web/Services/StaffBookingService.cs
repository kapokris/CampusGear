using System.Net;
using CampusGear.Web.Models;

namespace CampusGear.Web.Services
{
    // All the HttpClient calls for the staff pages are here.
    public class StaffBookingService : IStaffBookingService
    {
        private readonly HttpClient _httpClient;

        // HttpClient is injected by AddHttpClient<IStaffBookingService, StaffBookingService>() in Program.cs
        public StaffBookingService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // GET api/Bookings?status=Pending
        public async Task<List<StaffBookingDto>> GetByStatusAsync(string status)
        {
            var bookings = await _httpClient.GetFromJsonAsync<List<StaffBookingDto>>("api/Bookings?status=" + status);
            return bookings ?? new List<StaffBookingDto>();
        }

        // PUT api/Bookings/5/approve
        public async Task<BookingApiResult> ApproveAsync(int id)
        {
            var response = await _httpClient.PutAsync("api/Bookings/" + id + "/approve", null);
            return await ToApiResult(response);
        }

        // PUT api/Bookings/5/return
        public async Task<BookingApiResult> ReturnAsync(int id)
        {
            var response = await _httpClient.PutAsync("api/Bookings/" + id + "/return", null);
            return await ToApiResult(response);
        }

        private static async Task<BookingApiResult> ToApiResult(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode) return BookingApiResult.Ok();

            if (response.StatusCode == HttpStatusCode.NotFound) return BookingApiResult.NotFound();

            // 400: pass on the API's message
            return BookingApiResult.Fail(await response.Content.ReadAsStringAsync());
        }
    }
}
