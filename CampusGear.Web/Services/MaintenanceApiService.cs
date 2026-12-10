using System.Net;
using CampusGear.Web.Models;

namespace CampusGear.Web.Services
{
    // All the HttpClient calls for the maintenance pages are here.
    public class MaintenanceApiService : IMaintenanceApiService
    {
        private readonly HttpClient _httpClient;

        public MaintenanceApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // GET api/Maintenance
        public async Task<List<MaintenanceRecordDto>> GetAllAsync()
        {
            var records = await _httpClient.GetFromJsonAsync<List<MaintenanceRecordDto>>("api/Maintenance");
            return records ?? new List<MaintenanceRecordDto>();
        }

        // GET api/Maintenance/5
        public async Task<MaintenanceRecordDto?> GetByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync("api/Maintenance/" + id);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<MaintenanceRecordDto>();
        }

        // GET api/Equipment
        public async Task<List<EquipmentDto>> GetEquipmentAsync()
        {
            var equipment = await _httpClient.GetFromJsonAsync<List<EquipmentDto>>("api/Equipment");
            return equipment ?? new List<EquipmentDto>();
        }

        // POST api/Maintenance
        public async Task<BookingApiResult> CreateAsync(int equipmentId, string description)
        {
            var body = new MaintenanceRequestDto { EquipmentId = equipmentId, Description = description };
            var response = await _httpClient.PostAsJsonAsync("api/Maintenance", body);
            return await ToApiResult(response);
        }

        // PUT api/Maintenance/5
        public async Task<BookingApiResult> UpdateAsync(int id, string description)
        {
            var body = new MaintenanceRequestDto { Description = description };
            var response = await _httpClient.PutAsJsonAsync("api/Maintenance/" + id, body);
            return await ToApiResult(response);
        }

        // PUT api/Maintenance/5/complete
        public async Task<BookingApiResult> CompleteAsync(int id)
        {
            var response = await _httpClient.PutAsync("api/Maintenance/" + id + "/complete", null);
            return await ToApiResult(response);
        }

        // DELETE api/Maintenance/5
        public async Task<BookingApiResult> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync("api/Maintenance/" + id);
            return await ToApiResult(response);
        }

        private static async Task<BookingApiResult> ToApiResult(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode) return BookingApiResult.Ok();

            if (response.StatusCode == HttpStatusCode.NotFound) return BookingApiResult.NotFound();

            return BookingApiResult.Fail(
                await ApiErrorReader.ReadAsync(response, "The request could not be completed."));
        }
    }
}
