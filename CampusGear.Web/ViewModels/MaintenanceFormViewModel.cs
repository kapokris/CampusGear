using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CampusGear.Web.ViewModels
{
    // Used by the Create and Edit maintenance pages
    public class MaintenanceFormViewModel
    {
        public int MaintenanceRecordId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please choose an item.")]
        [Display(Name = "Equipment")]
        public int EquipmentId { get; set; }

        // Shown (read-only) on the Edit page
        [ValidateNever]
        public string EquipmentName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string Description { get; set; } = string.Empty;

        // Dropdown items for the Create page
        [ValidateNever]
        public List<SelectListItem> Equipment { get; set; } = new();
    }
}
