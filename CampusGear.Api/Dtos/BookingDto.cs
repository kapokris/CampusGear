namespace CampusGear.Api.Dtos
{
    public class BookingDto
    {
        public int BookingId { get; set; }
        public int EquipmentId { get; set; }
        public string EquipmentName { get; set; } = string.Empty;
        public int UserId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Duration { get; set; }
        public string Status { get; set; } = string.Empty;

        // Late fee on this booking ($5/day past EndDate). 0 when it wasn't late.
        // For an item still out and overdue, this is what it has built up to so far.
        public decimal LateFee { get; set; }

        // True when nothing is owed on this booking.
        public bool FeePaid { get; set; }
    }
}
