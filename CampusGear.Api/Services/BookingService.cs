using CampusGear.Api.Dtos;
using CampusGear.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusGear.Api.Services
{
    public class BookingService : IBookingService
    {
        public const int MaxActiveBookings = 3;
        public const decimal LateFeePerDay = 5m;

        private readonly AppDbContext _db;

        public BookingService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<ServiceResult<BookingDto>> CreateBookingAsync(CreateBookingRequest request)
        {
            DateTime startDate = request.StartDate.Date;
            DateTime endDate = startDate.AddDays(request.Duration * 7);

            if (startDate < DateTime.Today)
                return ServiceResult<BookingDto>.BadRequest("Start date cannot be in the past.");

            var equipment = await _db.Equipments.FindAsync(request.EquipmentId);
            if (equipment == null)
                return ServiceResult<BookingDto>.NotFound("Equipment not found.");

            // Rule: items with open maintenance (no CompletedAt yet) can't be booked.
            if (await IsUnderMaintenanceAsync(equipment.EquipmentId))
                return ServiceResult<BookingDto>.BadRequest(
                    $"{equipment.EquipmentName} is under maintenance and can't be booked right now.");

            if (!equipment.IsAvailable)
                return ServiceResult<BookingDto>.BadRequest("This item is not available for booking.");

            bool userExists = await _db.Users.AnyAsync(u => u.UserId == request.UserId);
            if (!userExists)
                return ServiceResult<BookingDto>.NotFound("User not found.");

            // Rule: no new bookings while the student owes late fees.
            decimal owed = await GetAmountOwedAsync(request.UserId);
            if (owed > 0)
                return ServiceResult<BookingDto>.BadRequest(
                    $"You have ${owed:0.00} in unpaid late fees. " +
                    "Return any overdue items and pay your fees before booking again.");

            // Rule: a student can have at most 3 active (Pending or Approved) bookings at once.
            int activeCount = await _db.Bookings.CountAsync(b =>
                b.UserId == request.UserId &&
                (b.Status == "Pending" || b.Status == "Approved"));

            if (activeCount >= MaxActiveBookings)
                return ServiceResult<BookingDto>.BadRequest(
                    $"You already have {activeCount} active bookings. The limit is {MaxActiveBookings}. " +
                    "Return or cancel a booking before making a new one.");

            // The rule: say no if the item is already booked for any part of that time.
            if (await IsAlreadyBookedAsync(request.EquipmentId, startDate, endDate, ignoreBookingId: null))
                return ServiceResult<BookingDto>.Conflict("This item is already booked for that time.");

            var booking = new Booking
            {
                EquipmentId = request.EquipmentId,
                UserId = request.UserId,
                StartDate = startDate,
                EndDate = endDate,
                Duration = request.Duration,
                Status = "Pending"
            };

            _db.Bookings.Add(booking);
            await _db.SaveChangesAsync();

            return ServiceResult<BookingDto>.Ok(ToDto(booking, equipment.EquipmentName));
        }

        public async Task<List<BookingDto>> GetBookingsAsync(int? userId, string? status)
        {
            var query = _db.Bookings.Include(b => b.Equipment).AsQueryable();

            if (userId != null)
                query = query.Where(b => b.UserId == userId);

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(b => b.Status == status);

            var bookings = await query.OrderBy(b => b.StartDate).ToListAsync();
            var fees = await GetFeesByBookingAsync(bookings.Select(b => b.BookingId).ToList());

            return bookings
                .Select(b => ToDto(b, b.Equipment?.EquipmentName, fees.GetValueOrDefault(b.BookingId)))
                .ToList();
        }

        public async Task<BookingDto?> GetBookingAsync(int id)
        {
            var booking = await _db.Bookings.Include(b => b.Equipment).FirstOrDefaultAsync(b => b.BookingId == id);
            if (booking == null)
                return null;

            var fee = await _db.LateFees.FirstOrDefaultAsync(f => f.BookingId == id);
            return ToDto(booking, booking.Equipment?.EquipmentName, fee);
        }

        public async Task<ServiceResult<BookingDto>> ApproveBookingAsync(int id)
        {
            var booking = await _db.Bookings.Include(b => b.Equipment).FirstOrDefaultAsync(b => b.BookingId == id);
            if (booking == null)
                return ServiceResult<BookingDto>.NotFound("Booking not found.");

            if (booking.Status != "Pending")
                return ServiceResult<BookingDto>.BadRequest("Only pending bookings can be approved.");

            booking.Status = "Approved";
            await _db.SaveChangesAsync();

            return ServiceResult<BookingDto>.Ok(ToDto(booking, booking.Equipment?.EquipmentName));
        }

        // Student cancels a booking. Pending or Approved bookings can be cancelled; finished ones can't.
        public async Task<ServiceResult<BookingDto>> CancelBookingAsync(int id)
        {
            var booking = await _db.Bookings.Include(b => b.Equipment).FirstOrDefaultAsync(b => b.BookingId == id);
            if (booking == null)
                return ServiceResult<BookingDto>.NotFound("Booking not found.");

            if (booking.Status != "Pending" && booking.Status != "Approved")
                return ServiceResult<BookingDto>.BadRequest($"A {booking.Status.ToLower()} booking can't be cancelled.");

            booking.Status = "Cancelled";
            await _db.SaveChangesAsync();

            return ServiceResult<BookingDto>.Ok(ToDto(booking, booking.Equipment?.EquipmentName));
        }

        // Student changes the dates of a booking. Only allowed while it is still Pending.
        public async Task<ServiceResult<BookingDto>> UpdateBookingAsync(int id, UpdateBookingRequest request)
        {
            var booking = await _db.Bookings.Include(b => b.Equipment).FirstOrDefaultAsync(b => b.BookingId == id);
            if (booking == null)
                return ServiceResult<BookingDto>.NotFound("Booking not found.");

            if (booking.Status != "Pending")
                return ServiceResult<BookingDto>.BadRequest("Only pending bookings can be edited.");

            DateTime startDate = request.StartDate.Date;
            DateTime endDate = startDate.AddDays(request.Duration * 7);

            if (startDate < DateTime.Today)
                return ServiceResult<BookingDto>.BadRequest("Start date cannot be in the past.");

            if (await IsUnderMaintenanceAsync(booking.EquipmentId))
                return ServiceResult<BookingDto>.BadRequest(
                    $"{booking.Equipment?.EquipmentName ?? "This item"} is under maintenance and can't be booked right now.");

            // Same double-booking rule as create, but the booking can't clash with itself.
            if (await IsAlreadyBookedAsync(booking.EquipmentId, startDate, endDate, ignoreBookingId: booking.BookingId))
                return ServiceResult<BookingDto>.Conflict("This item is already booked for that time.");

            booking.StartDate = startDate;
            booking.EndDate = endDate;
            booking.Duration = request.Duration;
            await _db.SaveChangesAsync();

            return ServiceResult<BookingDto>.Ok(ToDto(booking, booking.Equipment?.EquipmentName));
        }

        // Staff marks an approved booking as returned when the item comes back.
        // If it's late, a LateFee row is added: $5 for every day past EndDate.
        public async Task<ServiceResult<BookingDto>> MarkReturnedAsync(int id)
        {
            var booking = await _db.Bookings.Include(b => b.Equipment).FirstOrDefaultAsync(b => b.BookingId == id);
            if (booking == null)
                return ServiceResult<BookingDto>.NotFound("Booking not found.");

            if (booking.Status != "Approved")
                return ServiceResult<BookingDto>.BadRequest("Only approved bookings can be marked as returned.");

            booking.Status = "Returned";

            LateFee? fee = null;
            int daysLate = DaysLate(booking.EndDate, DateTime.Today);
            if (daysLate > 0)
            {
                fee = new LateFee
                {
                    BookingId = booking.BookingId,
                    Amount = daysLate * LateFeePerDay,
                    AssessedAt = DateTime.Now,
                    IsPaid = false
                };
                _db.LateFees.Add(fee);
            }

            await _db.SaveChangesAsync();

            return ServiceResult<BookingDto>.Ok(ToDto(booking, booking.Equipment?.EquipmentName, fee));
        }

        // Total the student owes right now:
        // unpaid LateFee rows, plus items still out past their EndDate ($5/day so far).
        private async Task<decimal> GetAmountOwedAsync(int userId)
        {
            decimal unpaidFees = await _db.LateFees
                .Where(f => !f.IsPaid && f.Booking!.UserId == userId)
                .SumAsync(f => (decimal?)f.Amount) ?? 0m;

            DateTime today = DateTime.Today;
            var overdueEndDates = await _db.Bookings
                .Where(b => b.UserId == userId && b.Status == "Approved" && b.EndDate < today)
                .Select(b => b.EndDate)
                .ToListAsync();

            decimal stillOut = overdueEndDates.Sum(end => DaysLate(end, today) * LateFeePerDay);

            return unpaidFees + stillOut;
        }

        // An item is under maintenance while it has a record that hasn't been completed.
        private Task<bool> IsUnderMaintenanceAsync(int equipmentId)
        {
            return _db.MaintenanceRecords.AnyAsync(m => m.EquipmentId == equipmentId && m.CompletedAt == null);
        }

        private static int DaysLate(DateTime endDate, DateTime day)
        {
            return Math.Max(0, (day.Date - endDate.Date).Days);
        }

        // Loads the LateFee row (if any) for each booking, so lists can show fees.
        private async Task<Dictionary<int, LateFee>> GetFeesByBookingAsync(List<int> bookingIds)
        {
            var fees = await _db.LateFees.Where(f => bookingIds.Contains(f.BookingId)).ToListAsync();
            return fees.GroupBy(f => f.BookingId).ToDictionary(g => g.Key, g => g.First());
        }

        // Two bookings overlap when each one starts before the other ends.
        // ignoreBookingId lets an edited booking skip comparing against itself.
        private Task<bool> IsAlreadyBookedAsync(int equipmentId, DateTime startDate, DateTime endDate, int? ignoreBookingId)
        {
            return _db.Bookings.AnyAsync(b =>
                b.EquipmentId == equipmentId &&
                b.BookingId != ignoreBookingId &&
                (b.Status == "Pending" || b.Status == "Approved") &&
                b.StartDate < endDate &&
                b.EndDate > startDate);
        }

        // fee = the booking's LateFee row, if it has one.
        // If there's no row yet but the item is still out and overdue, show what it's built up to so far.
        private static BookingDto ToDto(Booking b, string? equipmentName, LateFee? fee = null)
        {
            decimal lateFee;
            bool feePaid;

            if (fee != null)
            {
                lateFee = fee.Amount;
                feePaid = fee.IsPaid;
            }
            else if (b.Status == "Approved")
            {
                lateFee = DaysLate(b.EndDate, DateTime.Today) * LateFeePerDay;
                feePaid = lateFee == 0;
            }
            else
            {
                lateFee = 0;
                feePaid = true;
            }

            return new BookingDto
            {
                BookingId = b.BookingId,
                EquipmentId = b.EquipmentId,
                EquipmentName = equipmentName ?? string.Empty,
                UserId = b.UserId,
                StartDate = b.StartDate,
                EndDate = b.EndDate,
                Duration = b.Duration,
                Status = b.Status,
                LateFee = lateFee,
                FeePaid = feePaid
            };
        }
    }
}
