using CampusGear.Web.Models;

namespace CampusGear.Web.Services
{
    // The contract: what the staff pages can ask the CampusGear API to do.
    // StaffController depends on this interface, not on HttpClient,
    // so a unit test can use a fake (mock) service and run without the API.
    public interface IStaffBookingService
    {
        Task<List<StaffBookingDto>> GetByStatusAsync(string status);

        Task<BookingApiResult> ApproveAsync(int id);

        Task<BookingApiResult> ReturnAsync(int id);
    }
}
