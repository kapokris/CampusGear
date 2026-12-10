using System.ComponentModel.DataAnnotations;

namespace CampusGear.models
{
    public class LateFee
    {

        [Key]
        public int LateFeeId { get; set; }
        [Required]
        public int BookingId { get; set; }
        public Booking Booking { get; set; }
        [Required(ErrorMessage = "Late fee amount is required.")]
        [Range(0.01, 999999.99, ErrorMessage = "Late fee amount must be between 0.01 and 999999.99.")]
        public decimal Amount { get; set; }
        [Required(ErrorMessage = "Late fee date is required.")]
        public DateTime AssessedAt { get; set; }
        public bool IsPaid { get; set; }


    }
}
