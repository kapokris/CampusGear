using CampusGear.Api.Dtos;
using CampusGear.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CampusGear.Api.Controller
{
    // The controller only handles HTTP. All rules and database work live in IBookingService.
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookings;

        public BookingsController(IBookingService bookings)
        {
            _bookings = bookings;
        }

        // POST api/bookings
        [HttpPost]
        public async Task<ActionResult<BookingDto>> CreateBooking(CreateBookingRequest request)
        {
            var result = await _bookings.CreateBookingAsync(request);
            if (!result.Succeeded)
                return ToErrorResponse(result);

            return CreatedAtAction(nameof(GetBooking), new { id = result.Value!.BookingId }, result.Value);
        }

        // GET api/bookings
        [HttpGet]
        public async Task<ActionResult<List<BookingDto>>> GetBookings(int? userId, string? status)
        {
            return await _bookings.GetBookingsAsync(userId, status);
        }

        // GET api/bookings/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BookingDto>> GetBooking(int id)
        {
            var booking = await _bookings.GetBookingAsync(id);
            if (booking == null)
                return NotFound();

            return booking;
        }

        // PUT api/bookings/5/approve
        [HttpPut("{id}/approve")]
        public async Task<ActionResult<BookingDto>> ApproveBooking(int id)
        {
            return ToResponse(await _bookings.ApproveBookingAsync(id));
        }

        // PUT api/bookings/5/cancel
        [HttpPut("{id}/cancel")]
        public async Task<ActionResult<BookingDto>> CancelBooking(int id)
        {
            return ToResponse(await _bookings.CancelBookingAsync(id));
        }

        // PUT api/bookings/5   body: { "startDate": "2026-12-20", "duration": 2 }
        [HttpPut("{id}")]
        public async Task<ActionResult<BookingDto>> UpdateBooking(int id, UpdateBookingRequest request)
        {
            return ToResponse(await _bookings.UpdateBookingAsync(id, request));
        }

        // PUT api/bookings/5/return
        [HttpPut("{id}/return")]
        public async Task<ActionResult<BookingDto>> MarkReturned(int id)
        {
            return ToResponse(await _bookings.MarkReturnedAsync(id));
        }

        private ActionResult<BookingDto> ToResponse(ServiceResult<BookingDto> result)
        {
            return result.Succeeded ? result.Value! : ToErrorResponse(result);
        }

        private ActionResult ToErrorResponse<T>(ServiceResult<T> result) => result.Status switch
        {
            ServiceStatus.NotFound => NotFound(result.Error),
            ServiceStatus.Conflict => Conflict(result.Error),
            _ => BadRequest(result.Error)
        };
    }
}
