namespace CampusGear.Api.Services
{
    public enum ServiceStatus
    {
        Ok,
        NotFound,
        BadRequest,
        Conflict
    }

    // What a service hands back to a controller: either the value, or the reason it failed.
    // The controller turns the status into the right HTTP response (200, 404, 400, 409).
    public class ServiceResult<T>
    {
        public ServiceStatus Status { get; private init; }
        public T? Value { get; private init; }
        public string? Error { get; private init; }

        public bool Succeeded => Status == ServiceStatus.Ok;

        public static ServiceResult<T> Ok(T value) => new() { Status = ServiceStatus.Ok, Value = value };
        public static ServiceResult<T> NotFound(string error) => new() { Status = ServiceStatus.NotFound, Error = error };
        public static ServiceResult<T> BadRequest(string error) => new() { Status = ServiceStatus.BadRequest, Error = error };
        public static ServiceResult<T> Conflict(string error) => new() { Status = ServiceStatus.Conflict, Error = error };
    }
}
