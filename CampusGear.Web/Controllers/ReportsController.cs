using CampusGear.Web.Models;
using CampusGear.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusGear.Web.Controllers
{
    // Only Admin can open the report page.
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        private readonly IReportApiService _reportService;

        public ReportsController(IReportApiService reportService)
        {
            _reportService = reportService;
        }

        // GET: /Reports
        public async Task<IActionResult> Index()
        {
            ReportDto report;

            try
            {
                report = await _reportService.GetReportAsync();
            }
            catch (HttpRequestException)
            {
                ViewBag.ErrorMessage = "Unable to load the report. Please try again later.";
                report = new ReportDto();
            }

            return View(report);
        }
    }
}
