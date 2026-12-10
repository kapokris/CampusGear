using CampusGear.Api.Dtos;
using CampusGear.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CampusGear.Api.Controller
{
    // Data for the admin report page.
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reports;

        public ReportsController(IReportService reports)
        {
            _reports = reports;
        }

        // GET api/reports
        [HttpGet]
        public async Task<ActionResult<ReportDto>> GetReport()
        {
            return await _reports.GetReportAsync();
        }
    }
}
