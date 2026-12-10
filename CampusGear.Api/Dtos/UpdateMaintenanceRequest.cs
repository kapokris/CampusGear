using System.ComponentModel.DataAnnotations;

namespace CampusGear.Api.Dtos
{
    // Body for PUT api/maintenance/{id}: only the description can be changed.
    public class UpdateMaintenanceRequest
    {
        [Required(ErrorMessage = "Description is required.")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string Description { get; set; } = string.Empty;
    }
}
