using System.ComponentModel.DataAnnotations;

namespace CampusGear.Web.ViewModels
{
    public class EditBookingViewModel
    {
        [Required]
        public int BookingId { get; set; }

        public string? EquipmentName { get; set; }

        [Required(ErrorMessage = "Please select a start date.")]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime? StartDate { get; set; }

        [Required(ErrorMessage = "Please select a booking duration.")]
        [Range(1, 4, ErrorMessage = "Duration must be between 1 and 4 weeks.")]
        [Display(Name = "Booking Duration (Weeks)")]
        public int? Duration { get; set; }
    }
}