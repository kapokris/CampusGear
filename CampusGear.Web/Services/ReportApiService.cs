using CampusGear.Web.Models;

namespace CampusGear.Web.Services
{
    public class ReportApiService : IReportApiService
    {
        private readonly HttpClient _httpClient;

        public ReportApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // GET api/Reports
        public async Task<ReportDto> GetReportAsync()
        {
            var report = await _httpClient.GetFromJsonAsync<ReportDto>("api/Reports");
            return report ?? new ReportDto();
        }
    }
}
