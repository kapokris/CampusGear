using CampusGear.Web.Models;

namespace CampusGear.Web.Services
{
    public interface IReportApiService
    {
        // GET api/Reports
        Task<ReportDto> GetReportAsync();
    }
}
