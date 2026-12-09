using System.ComponentModel.DataAnnotations;

namespace CampusGear.Api.Dtos
{
    // Body for PUT api/bookings/{id}: the new dates for a pending booking.
    public class UpdateBookingRequest
    {
        public DateTime StartDate { get; set; }

        [Range(1, 4, ErrorMessage = "Duration must be between 1 to 4 weeks")]
        public int Duration { get; set; }
    }
}
