namespace CampusGear.Web.Services
{
    // The result of an Approve or Return call to the API.
    // Success = it worked, IsNotFound = booking missing, ErrorMessage = the API's message
    public class BookingApiResult
    {
        public bool Success { get; init; }
        public bool IsNotFound { get; init; }
        public string? ErrorMessage { get; init; }

        public static BookingApiResult Ok() => new() { Success = true };

        public static BookingApiResult NotFound() => new() { IsNotFound = true };

        public static BookingApiResult Fail(string message) => new() { ErrorMessage = message };
    }
}
