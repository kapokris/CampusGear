using CampusGear.Api.Dtos;

namespace CampusGear.Api.Services
{
    public interface IBookingService
    {
        Task<ServiceResult<BookingDto>> CreateBookingAsync(CreateBookingRequest request);
        Task<List<BookingDto>> GetBookingsAsync(int? userId, string? status);
        Task<BookingDto?> GetBookingAsync(int id);
        Task<ServiceResult<BookingDto>> ApproveBookingAsync(int id);
        Task<ServiceResult<BookingDto>> CancelBookingAsync(int id);
        Task<ServiceResult<BookingDto>> UpdateBookingAsync(int id, UpdateBookingRequest request);
        Task<ServiceResult<BookingDto>> MarkReturnedAsync(int id);
    }
}
