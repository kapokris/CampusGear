using System.ComponentModel.DataAnnotations;

namespace CampusGear.Api.Dtos
{
    // Body for POST api/maintenance: staff log an item going in for repair.
    public class CreateMaintenanceRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "Please choose an item.")]
        public int EquipmentId { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string Description { get; set; } = string.Empty;
    }
}
