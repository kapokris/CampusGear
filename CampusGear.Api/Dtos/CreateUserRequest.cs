using System.ComponentModel.DataAnnotations;

namespace CampusGear.Api.Dtos
{
    // Body for POST api/users: the website calls this when a new student registers,
    // so the student exists in the API and can make bookings.
    public class CreateUserRequest
    {
        [Required(ErrorMessage = "First name is required.")]
        [StringLength(80, ErrorMessage = "First name cannot exceed 80 characters.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(80, ErrorMessage = "Last name cannot exceed 80 characters.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Email is not a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Student number is required.")]
        [StringLength(20, ErrorMessage = "Student number cannot exceed 20 characters.")]
        public string StudentNumber { get; set; } = string.Empty;
    }
}
