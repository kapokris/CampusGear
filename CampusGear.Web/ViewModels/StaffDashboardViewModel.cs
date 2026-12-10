using CampusGear.Web.Models;

namespace CampusGear.Web.ViewModels
{
    public class StaffDashboardViewModel
    {
        public List<StaffBookingDto> PendingBookings { get; set; } = new();

        public List<StaffBookingDto> ApprovedBookings { get; set; } = new();
    }
}
