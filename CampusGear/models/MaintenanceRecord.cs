using System.ComponentModel.DataAnnotations;

namespace CampusGear.models
{
    public class MaintenanceRecord
    {
        [Key]
        public int MaintenanceRecordId { get; set; }

        [Required]
        public int EquipmentId { get; set; }

        public Equipment Equipment { get; set; }
        [Required(ErrorMessage = "Description is required.")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
       
        public string Description { get; set; }
        [Required(ErrorMessage = "Start date is required.")]
        public DateTime StartedAt { get; set; }

        public DateTime? CompletedAt { get; set; } //? can be null 
    }
}
