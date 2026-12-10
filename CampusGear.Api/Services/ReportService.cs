using CampusGear.Api.Dtos;
using CampusGear.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusGear.Api.Services
{
    // Ravneet's admin report (from her ReportController), moved into the API.
    // Her version used a "Borrowed" status and BookingDate; the API's equivalents are
    // "Approved" (item is out) and StartDate/EndDate.
    public class ReportService : IReportService
    {
        private readonly AppDbContext _db;

        public ReportService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<ReportDto> GetReportAsync()
        {
            DateTime today = DateTime.Today;

            // Most borrowed: bookings that actually went out (Approved now, or Returned).
            var mostBorrowed = await _db.Equipments
                .Select(e => new MostBorrowedItemDto
                {
                    EquipmentId = e.EquipmentId,
                    EquipmentName = e.EquipmentName,
                    TotalBookings = e.Bookings.Count(b => b.Status == "Approved" || b.Status == "Returned")
                })
                .OrderByDescending(x => x.TotalBookings)
                .ThenBy(x => x.EquipmentName)
                .ToListAsync();

            // Overdue: still out (Approved) and past the end date.
            var overdue = await _db.Bookings
                .Include(b => b.Equipment)
                .Where(b => b.Status == "Approved" && b.EndDate < today)
                .OrderBy(b => b.EndDate)
                .ToListAsync();

            var overdueDtos = overdue.Select(b =>
            {
                int days = Math.Max(0, (today - b.EndDate.Date).Days);
                return new OverdueBookingDto
                {
                    BookingId = b.BookingId,
                    UserId = b.UserId,
                    EquipmentName = b.Equipment?.EquipmentName ?? string.Empty,
                    StartDate = b.StartDate,
                    EndDate = b.EndDate,
                    DaysOverdue = days,
                    LateFeeSoFar = days * BookingService.LateFeePerDay
                };
            }).ToList();

            decimal totalLateFees = await _db.LateFees.SumAsync(f => (decimal?)f.Amount) ?? 0m;
            decimal unpaidLateFees = await _db.LateFees.Where(f => !f.IsPaid).SumAsync(f => (decimal?)f.Amount) ?? 0m;

            return new ReportDto
            {
                MostBorrowed = mostBorrowed,
                OverdueBookings = overdueDtos,
                TotalLateFees = totalLateFees,
                UnpaidLateFees = unpaidLateFees
            };
        }
    }
}
