using CampusGear.Api.Dtos;

namespace CampusGear.Api.Services
{
    public interface IReportService
    {
        Task<ReportDto> GetReportAsync();
    }
}
