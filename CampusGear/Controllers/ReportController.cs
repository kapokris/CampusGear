using CampusGear.models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusGear.Controllers
{
    public class ReportController : Controller
    {
        private readonly AppDbContext _context;

        public ReportController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            
            var mostBorrowed = _context.Equipments
                .Include(e => e.Bookings)
                .OrderByDescending(e => e.Bookings.Count(
                    b => b.Status == "Borrowed" ||
                         b.Status == "Returned"))
                .ToList();

            ViewBag.MostBorrowed = mostBorrowed;

            
            var overdueBookings = _context.Bookings
                .Include(b => b.Equipment)
                .Where(b => b.BookingDate.AddDays(b.Duration * 7) < DateTime.Now
                    && b.Status == "Borrowed")
                .ToList();

            ViewBag.OverdueBookings = overdueBookings;

         
            var totalLateFees = _context.LateFees
                .Sum(l => l.Amount);

            ViewBag.TotalLateFees = totalLateFees;

            return View();
        }
    }
}