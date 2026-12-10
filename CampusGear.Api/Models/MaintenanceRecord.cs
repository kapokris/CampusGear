using System.ComponentModel.DataAnnotations;

namespace CampusGear.Api.Models
{
    // Ravneet's MaintenanceRecord table (from ravneet-final), brought into the API.
    // An item is under maintenance while it has a record with no CompletedAt.
    public class MaintenanceRecord
    {
        [Key]
        public int MaintenanceRecordId { get; set; }

        [Required]
        public int EquipmentId { get; set; }
        public Equipment? Equipment { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Start date is required.")]
        public DateTime StartedAt { get; set; }

        // null = still being repaired
        public DateTime? CompletedAt { get; set; }
    }
}
