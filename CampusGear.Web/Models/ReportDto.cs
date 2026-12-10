namespace CampusGear.Web.Models
{
    // Everything the admin report page shows, from GET api/Reports
    public class ReportDto
    {
        public List<MostBorrowedItemDto> MostBorrowed { get; set; } = new();
        public List<OverdueBookingDto> OverdueBookings { get; set; } = new();
        public decimal TotalLateFees { get; set; }
        public decimal UnpaidLateFees { get; set; }
    }

    public class MostBorrowedItemDto
    {
        public int EquipmentId { get; set; }
        public string EquipmentName { get; set; } = string.Empty;
        public int TotalBookings { get; set; }
    }

    public class OverdueBookingDto
    {
        public int BookingId { get; set; }
        public int UserId { get; set; }
        public string EquipmentName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int DaysOverdue { get; set; }
        public decimal LateFeeSoFar { get; set; }
    }
}
