namespace CampusGear.Api.Dtos
{
    // Everything the admin report page shows, from GET api/reports.
    public class ReportDto
    {
        public List<MostBorrowedItemDto> MostBorrowed { get; set; } = new();
        public List<OverdueBookingDto> OverdueBookings { get; set; } = new();

        // Sum of every late fee ever charged.
        public decimal TotalLateFees { get; set; }

        // The part of TotalLateFees that hasn't been paid yet.
        public decimal UnpaidLateFees { get; set; }
    }

    public class MostBorrowedItemDto
    {
        public int EquipmentId { get; set; }
        public string EquipmentName { get; set; } = string.Empty;

        // Bookings that actually went out (Approved or Returned).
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

        // $5 per day overdue so far.
        public decimal LateFeeSoFar { get; set; }
    }
}
