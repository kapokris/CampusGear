using CampusGear.Web.Services;
using CampusGear.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusGear.Web.Controllers
{
    // Only Staff and Admin can open these pages.
    // The controller depends on IStaffBookingService, not on HttpClient.
    [Authorize(Roles = "Staff,Admin")]
    public class StaffController : Controller
    {
        private readonly IStaffBookingService _bookingService;

        public StaffController(IStaffBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        // GET: /Staff
        public async Task<IActionResult> Index()
        {
            var vm = new StaffDashboardViewModel
            {
                PendingBookings = await _bookingService.GetByStatusAsync("Pending"),
                ApprovedBookings = await _bookingService.GetByStatusAsync("Approved")
            };

            return View(vm);
        }

        // POST: /Staff/Approve/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var result = await _bookingService.ApproveAsync(id);

            if (result.IsNotFound)
                return NotFound();

            if (result.Success)
                TempData["Message"] = "Booking #" + id + " approved.";
            else
                TempData["Error"] = result.ErrorMessage ?? "The booking could not be approved.";

            return RedirectToAction(nameof(Index));
        }

        // POST: /Staff/MarkReturned/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkReturned(int id)
        {
            var result = await _bookingService.ReturnAsync(id);

            if (result.IsNotFound)
                return NotFound();

            if (result.Success)
                TempData["Message"] = "Booking #" + id + " marked as returned.";
            else
                TempData["Error"] = result.ErrorMessage ?? "The booking could not be marked as returned.";

            return RedirectToAction(nameof(Index));
        }
    }
}
