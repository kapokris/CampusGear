using CampusGear.Web.Models;
using Microsoft.AspNetCore.Mvc;
using CampusGear.Web.ViewModels;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace CampusGear.Web.Controllers
{
    public class EquipmentController : Controller
    {
        private readonly HttpClient _client;
        private readonly UserManager<IdentityUser> _userManager;

        public EquipmentController(IHttpClientFactory factory, UserManager<IdentityUser> userManager)
        {
            _client = factory.CreateClient("CampusGearApi");
            _userManager = userManager;
        }

        // GET (/Equipment)
        public async Task<IActionResult> Index(
            string? search,
            int? categoryId,
            bool? available)
        {
            List<EquipmentDto> equipment;

            try
            {
                equipment = await _client.GetFromJsonAsync<List<EquipmentDto>>("api/Equipment") ?? new List<EquipmentDto>();
            }
            catch (HttpRequestException)
            {
                ViewBag.ErrorMessage = "Unable to load equipment. Please try again later.";

                equipment = new List<EquipmentDto>();
            }
            catch (TaskCanceledException)
            {
                ViewBag.ErrorMessage = "The equipment request timed out. Please try again.";

                equipment = new List<EquipmentDto>();
            }

            // Build category options before applying equipment filters.
            ViewBag.Categories = equipment
                .Where(e => e.CategoryId > 0 &&
                            !string.IsNullOrWhiteSpace(e.CategoryName))
                .GroupBy(e => e.CategoryId)
                .Select(g => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = g.Key.ToString(),
                    Text = g.First().CategoryName,
                    Selected = categoryId == g.Key
                })
                .OrderBy(c => c.Text)
                .ToList();

            if (!string.IsNullOrWhiteSpace(search))
            {
                equipment = equipment
                    .Where(e => e.EquipmentName.Contains(
                        search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (categoryId.HasValue)
            {
                equipment = equipment
                    .Where(e => e.CategoryId == categoryId.Value)
                    .ToList();
            }

            if (available.HasValue)
            {
                equipment = equipment
                    .Where(e => e.IsAvailable == available.Value)
                    .ToList();
            }

            ViewBag.Search = search;
            ViewBag.CategoryId = categoryId;
            ViewBag.Available = available;

            return View(equipment);
        }

        // GET (/Equipment/Book/id)
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Book(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            EquipmentDto? equipment;

            try
            {
                equipment = await _client.GetFromJsonAsync<EquipmentDto>($"api/Equipment/{id}");
            }
            catch (HttpRequestException)
            {
                TempData["ErrorMessage"] = "Unable to load the selected equipment. Please try again.";

                return RedirectToAction("Index");
            }
            catch (TaskCanceledException)
            {
                TempData["ErrorMessage"] = "The equipment request timed out. Please try again.";

                return RedirectToAction("Index");
            }

            if (equipment == null)
            {
                return NotFound();
            }

            if (!equipment.IsAvailable)
            {
                TempData["ErrorMessage"] = "This equipment is currently unavailable.";

                return RedirectToAction("Index");
            }

            var model = new BookingViewModel
            {
                EquipmentId = equipment.EquipmentId,
                EquipmentName = equipment.EquipmentName,
                StartDate = DateTime.Today
            };

            return View(model);
        }

        // POST (/Equipment/Book
        [Authorize(Roles = "Student")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(BookingViewModel model)
        {
            if(model.EquipmentId <= 0)
            {
                ModelState.AddModelError("EquipmentId", "Invalid equipment selection.");
            }

            if (model.StartDate.HasValue && model.StartDate.Value.Date < DateTime.Today)
            {
                ModelState.AddModelError(
                    nameof(model.StartDate),
                    "Start date cannot be in the past.");
            }

            if (!ModelState.IsValid || !model.Duration.HasValue || !model.StartDate.HasValue)
            {
                await LoadEquipmentName(model);
                return View(model);
            }

            // Resolve the authenticated student's API account.
            UserDto? student;

            try
            {
                student = await GetCurrentStudentAsync();
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(
                    "",
                    "Unable to verify your student account. Please try again later.");

                await LoadEquipmentName(model);
                return View(model);
            }
            catch (TaskCanceledException)
            {
                ModelState.AddModelError(
                    "",
                    "Student account verification timed out. Please try again.");

                await LoadEquipmentName(model);
                return View(model);
            }
            catch (JsonException)
            {
                ModelState.AddModelError(
                    "",
                    "Unable to process your student account information.");

                await LoadEquipmentName(model);
                return View(model);
            }

            if (student == null)
            {
                ModelState.AddModelError(
                    "",
                    "Your login account is not linked to a student record. Please contact an administrator.");

                await LoadEquipmentName(model);
                return View(model);
            }

            var booking = new BookingRequestDto
            {
                EquipmentId = model.EquipmentId,
                UserId = student.UserId,
                StartDate = model.StartDate.Value.Date,
                Duration = model.Duration.Value
            };

            HttpResponseMessage response;

            try
            {
                response = await _client.PostAsJsonAsync("api/Bookings", booking);
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError("", "Unable to connect to the booking service. Please try again later.");

                await LoadEquipmentName(model);
                return View(model);
            }
            catch (TaskCanceledException)
            {
                ModelState.AddModelError("", "The booking request timed out. Please check your bookings before trying again.");

                await LoadEquipmentName(model);
                return View(model);
            }

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Your booking request was submitted successfully.";

                return RedirectToAction("Index");
            }

            string errorMessage = await GetApiErrorMessage(response, "Unable to submit booking. Please try again.");

            ModelState.AddModelError("", errorMessage);

            await LoadEquipmentName(model);
            return View(model);
        }

        // GET (/Equipment/MyBookings
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> MyBookings()
        {
            var bookings = new List<BookingDto>();

            try
            {
                var student = await GetCurrentStudentAsync();

                if (student == null)
                {
                    ViewBag.ErrorMessage =
                        "Your login account is not linked to a student record. Please contact an administrator.";

                    return View(bookings);
                }

                bookings = await _client.GetFromJsonAsync<List<BookingDto>>(
                    $"api/Bookings?userId={student.UserId}")
                    ?? new List<BookingDto>();

                // Only display bookings belonging to the authenticated student.
                bookings = bookings
                    .Where(b => b.UserId == student.UserId)
                    .ToList();
            }
            catch (HttpRequestException)
            {
                ViewBag.ErrorMessage =
                    "Unable to load your bookings. Please try again later.";
            }
            catch (TaskCanceledException)
            {
                ViewBag.ErrorMessage =
                    "The booking request timed out. Please try again.";
            }
            catch (JsonException)
            {
                ViewBag.ErrorMessage =
                    "Unable to process your booking information.";
            }

            return View(bookings);
        }

        // POST (/Equipment/CancelBooking/id)
        [Authorize(Roles = "Student")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelBooking(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            try
            {
                var student = await GetCurrentStudentAsync();

                if (student == null)
                {
                    TempData["ErrorMessage"] =
                        "Your login account is not linked to a student record. Please contact an administrator.";

                    return RedirectToAction(nameof(MyBookings));
                }

                // Retrieve the booking before attempting cancellation.
                using var bookingResponse = await _client.GetAsync($"api/Bookings/{id}");

                if (bookingResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return NotFound();
                }

                bookingResponse.EnsureSuccessStatusCode();

                var booking = await bookingResponse.Content.ReadFromJsonAsync<BookingDto>();

                if (booking == null)
                {
                    return NotFound();
                }

                // Prevent students from cancelling another student's booking.
                if (booking.UserId != student.UserId)
                {
                    return Forbid();
                }

                bool isPending = string.Equals(booking.Status, "Pending", StringComparison.OrdinalIgnoreCase);

                bool isApproved = string.Equals(booking.Status, "Approved", StringComparison.OrdinalIgnoreCase);

                if (!isPending && !isApproved)
                {
                    TempData["ErrorMessage"] =
                        "Only pending or approved bookings can be cancelled.";

                    return RedirectToAction(nameof(MyBookings));
                }

                // Submit the cancellation request to the API.
                using var response = await _client.PutAsync($"api/Bookings/{id}/cancel", null);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] =
                        "Your booking was cancelled successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = await GetApiErrorMessage(
                        response,
                        "Unable to cancel your booking. Please try again.");
                }
            }
            catch (HttpRequestException)
            {
                TempData["ErrorMessage"] =
                    "Unable to connect to the booking service. Please try again later.";
            }
            catch (TaskCanceledException)
            {
                TempData["ErrorMessage"] =
                    "The cancellation request timed out. Please check your booking status before trying again.";
            }
            catch (JsonException)
            {
                TempData["ErrorMessage"] =
                    "Unable to process your booking information.";
            }

            return RedirectToAction(nameof(MyBookings));
        }

        // GET (/Equipment/EditBooking/id)
        [Authorize(Roles = "Student")]
        [HttpGet]
        public async Task<IActionResult> EditBooking(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            try
            {
                var student = await GetCurrentStudentAsync();

                if (student == null)
                {
                    TempData["ErrorMessage"] =
                        "Your login account is not linked to a student record. Please contact an administrator.";

                    return RedirectToAction(nameof(MyBookings));
                }

                // Retrieve the existing booking.
                using var response = await _client.GetAsync($"api/Bookings/{id}");

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return NotFound();
                }

                response.EnsureSuccessStatusCode();

                var booking = await response.Content.ReadFromJsonAsync<BookingDto>();

                if (booking == null)
                {
                    return NotFound();
                }

                // Verify that the booking belongs to the current student.
                if (booking.UserId != student.UserId)
                {
                    return Forbid();
                }

                // Only pending bookings can be edited.
                if (!string.Equals(booking.Status, "Pending", StringComparison.OrdinalIgnoreCase))
                {
                    TempData["ErrorMessage"] =
                        "Only pending bookings can be edited.";

                    return RedirectToAction(nameof(MyBookings));
                }

                // Populate the form with the existing booking details.
                var model = new EditBookingViewModel
                {
                    BookingId = booking.BookingId,
                    EquipmentName = booking.EquipmentName,
                    StartDate = booking.StartDate.Date,
                    Duration = booking.Duration
                };

                return View(model);
            }
            catch (HttpRequestException)
            {
                TempData["ErrorMessage"] =
                    "Unable to load the selected booking. Please try again later.";
            }
            catch (TaskCanceledException)
            {
                TempData["ErrorMessage"] =
                    "The booking request timed out. Please try again.";
            }
            catch (JsonException)
            {
                TempData["ErrorMessage"] =
                    "Unable to process your booking information.";
            }

            return RedirectToAction(nameof(MyBookings));
        }

        // POST (/Equipment/EditBooking)
        [Authorize(Roles = "Student")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditBooking(EditBookingViewModel model)
        {
            if (model.BookingId <= 0)
            {
                return BadRequest();
            }

            try
            {
                var student = await GetCurrentStudentAsync();

                if (student == null)
                {
                    TempData["ErrorMessage"] =
                        "Your login account is not linked to a student record. Please contact an administrator.";

                    return RedirectToAction(nameof(MyBookings));
                }

                // Retrieve the booking to verify ownership and status.
                using var bookingResponse = await _client.GetAsync($"api/Bookings/{model.BookingId}");

                if (bookingResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return NotFound();
                }

                bookingResponse.EnsureSuccessStatusCode();

                var booking = await bookingResponse.Content.ReadFromJsonAsync<BookingDto>();

                if (booking == null)
                {
                    return NotFound();
                }

                // Prevent students from editing another student's booking.
                if (booking.UserId != student.UserId)
                {
                    return Forbid();
                }

                // Only pending bookings can be edited.
                if (!string.Equals(booking.Status, "Pending", StringComparison.OrdinalIgnoreCase))
                {
                    TempData["ErrorMessage"] =
                        "Only pending bookings can be edited.";

                    return RedirectToAction(nameof(MyBookings));
                }

                // Restore the equipment name using the API response.
                model.EquipmentName = booking.EquipmentName;

                // Validate the selected start date.
                if (model.StartDate.HasValue && model.StartDate.Value.Date < DateTime.Today)
                {
                    ModelState.AddModelError(nameof(model.StartDate), "Start date cannot be in the past.");
                }

                if (!ModelState.IsValid || !model.StartDate.HasValue || !model.Duration.HasValue)
                {
                    return View(model);
                }

                // Construct the API update request.
                var updateRequest = new UpdateBookingRequestDto
                {
                    StartDate = model.StartDate.Value.Date,
                    Duration = model.Duration.Value
                };

                // Submit the updated booking details.
                using var response = await _client.PutAsJsonAsync($"api/Bookings/{model.BookingId}", updateRequest);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] =
                        "Your booking was updated successfully.";

                    return RedirectToAction(nameof(MyBookings));
                }

                string errorMessage = await GetApiErrorMessage(response, "Unable to update your booking. Please try again.");

                ModelState.AddModelError("", errorMessage);

                return View(model);
            }
            catch (HttpRequestException)
            {
                TempData["ErrorMessage"] =
                    "Unable to connect to the booking service. Please try again later.";
            }
            catch (TaskCanceledException)
            {
                TempData["ErrorMessage"] =
                    "The update request timed out. Please check your booking before trying again.";
            }
            catch (JsonException)
            {
                TempData["ErrorMessage"] =
                    "Unable to process your booking information.";
            }

            return RedirectToAction(nameof(MyBookings));
        }

        // Helper to establish the connection between the ASP.NET Core Identity and API
        private async Task<UserDto?> GetCurrentStudentAsync()
        {
            if (User.Identity?.IsAuthenticated != true || !User.IsInRole("Student"))
            {
                return null;
            }

            var identityUser = await _userManager.GetUserAsync(User);

            if (string.IsNullOrWhiteSpace(identityUser?.Email))
            {
                return null;
            }

            string email = Uri.EscapeDataString(identityUser.Email);

            using var response = await _client.GetAsync(
                $"api/users?email={email}");

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();

            var student = await response.Content.ReadFromJsonAsync<UserDto>();

            if (student == null || student.UserId <= 0)
            {
                return null;
            }

            return student;
        }

        private async Task<string> GetApiErrorMessage(HttpResponseMessage response, string fallbackMessage)
        {
            // Avoid exposing internal server errors to students.
            if ((int)response.StatusCode >= 500)
            {
                return fallbackMessage;
            }

            string content = await response.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(content))
            {
                return fallbackMessage;
            }

            try
            {
                using var document = JsonDocument.Parse(content);
                var root = document.RootElement;

                if (root.ValueKind == JsonValueKind.String)
                {
                    return root.GetString() ?? fallbackMessage;
                }

                if (root.ValueKind == JsonValueKind.Object)
                {
                    if (root.TryGetProperty("errors", out var errors) &&
                        errors.ValueKind == JsonValueKind.Object)
                    {
                        var messages = new List<string>();

                        foreach (var error in errors.EnumerateObject())
                        {
                            if (error.Value.ValueKind == JsonValueKind.Array)
                            {
                                foreach (var message in error.Value.EnumerateArray())
                                {
                                    if (message.ValueKind == JsonValueKind.String)
                                    {
                                        messages.Add(message.GetString()!);
                                    }
                                }
                            }
                        }

                        if (messages.Count > 0)
                        {
                            return string.Join(" ", messages);
                        }
                    }

                    foreach (var property in new[] { "message", "detail", "title" })
                    {
                        if (root.TryGetProperty(property, out var value) &&
                            value.ValueKind == JsonValueKind.String)
                        {
                            return value.GetString() ?? fallbackMessage;
                        }
                    }
                }
            }
            catch (JsonException)
            {
                // The API may return a plain-text error message.
                if (response.Content.Headers.ContentType?.MediaType == "text/plain")
                {
                    return content;
                }
            }

            return fallbackMessage;
        }

        // Helper method
        private async Task LoadEquipmentName(BookingViewModel model)
        {
            model.EquipmentName = "Selected Equipment";

            if (model.EquipmentId <= 0)
            {
                return;
            }

            try
            {
                var equipment = await _client.GetFromJsonAsync<EquipmentDto>($"api/Equipment/{model.EquipmentId}");

                model.EquipmentName = equipment?.EquipmentName ?? "Selected Equipment";
            }
            catch (HttpRequestException)
            {
                // When the API is unavailable, we keep the fallback name
            }
            catch (TaskCanceledException)
            {
                // If the request times out, then we keep the fallback name
            }
        }
    }
}