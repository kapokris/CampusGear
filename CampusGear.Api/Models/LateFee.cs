using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusGear.Api.Models
{
    // Ravneet's LateFee table (from ravneet-final), brought into the API.
    // One row per late return: $5 for every day past the booking's EndDate.
    public class LateFee
    {
        [Key]
        public int LateFeeId { get; set; }

        [Required]
        public int BookingId { get; set; }
        public Booking? Booking { get; set; }

        [Required(ErrorMessage = "Late fee amount is required.")]
        [Column(TypeName = "decimal(10,2)")]
        [Range(0.01, 999999.99, ErrorMessage = "Late fee amount must be between 0.01 and 999999.99.")]
        public decimal Amount { get; set; }

        // When the fee was charged (the day the item came back late).
        [Required(ErrorMessage = "Late fee date is required.")]
        public DateTime AssessedAt { get; set; }

        public bool IsPaid { get; set; }
    }
}
