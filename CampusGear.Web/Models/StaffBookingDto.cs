namespace CampusGear.Web.Models
{
    public class StaffBookingDto
    {
        public int BookingId { get; set; }
        public int EquipmentId { get; set; }
        public string EquipmentName { get; set; } = "";
        public int UserId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Duration { get; set; }
        public string Status { get; set; } = "";

        // $5 per day past the end date (0 when not late)
        public decimal LateFee { get; set; }
        public bool FeePaid { get; set; }
    }
}
