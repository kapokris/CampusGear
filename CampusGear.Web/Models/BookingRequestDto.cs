namespace CampusGear.Web.Models
{
    public class BookingRequestDto
    {
        public int EquipmentId { get; set; }

        public int UserId { get; set; }

        public DateTime StartDate { get; set; }

        public int Duration { get; set; }
    }
}