using CampusGear.Api.Dtos;
using CampusGear.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusGear.Api.Services
{
    public class BookingService : IBookingService
    {
        public const int MaxActiveBookings = 3;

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

            if (!equipment.IsAvailable)
                return ServiceResult<BookingDto>.BadRequest("This item is not available for booking.");

            bool userExists = await _db.Users.AnyAsync(u => u.UserId == request.UserId);
            if (!userExists)
                return ServiceResult<BookingDto>.NotFound("User not found.");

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
            return bookings.Select(b => ToDto(b, b.Equipment?.EquipmentName)).ToList();
        }

        public async Task<BookingDto?> GetBookingAsync(int id)
        {
            var booking = await _db.Bookings.Include(b => b.Equipment).FirstOrDefaultAsync(b => b.BookingId == id);
            return booking == null ? null : ToDto(booking, booking.Equipment?.EquipmentName);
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
        // (Late fees will be worked out here once Ravneet's LateFee table exists.)
        public async Task<ServiceResult<BookingDto>> MarkReturnedAsync(int id)
        {
            var booking = await _db.Bookings.Include(b => b.Equipment).FirstOrDefaultAsync(b => b.BookingId == id);
            if (booking == null)
                return ServiceResult<BookingDto>.NotFound("Booking not found.");

            if (booking.Status != "Approved")
                return ServiceResult<BookingDto>.BadRequest("Only approved bookings can be marked as returned.");

            booking.Status = "Returned";
            await _db.SaveChangesAsync();

            return ServiceResult<BookingDto>.Ok(ToDto(booking, booking.Equipment?.EquipmentName));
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

        private static BookingDto ToDto(Booking b, string? equipmentName) => new BookingDto
        {
            BookingId = b.BookingId,
            EquipmentId = b.EquipmentId,
            EquipmentName = equipmentName ?? string.Empty,
            UserId = b.UserId,
            StartDate = b.StartDate,
            EndDate = b.EndDate,
            Duration = b.Duration,
            Status = b.Status
        };
    }
}
