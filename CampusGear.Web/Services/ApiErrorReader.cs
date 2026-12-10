using System.Text.Json;

namespace CampusGear.Web.Services
{
    // Turns an error response from the API into one readable message.
    // The API sends either plain text ("A student with this email already exists.")
    // or a validation response with an "errors" list.
    public static class ApiErrorReader
    {
        public static async Task<string> ReadAsync(HttpResponseMessage response, string fallback)
        {
            // Don't show server errors to the user
            if ((int)response.StatusCode >= 500)
                return fallback;

            string content = await response.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(content))
                return fallback;

            try
            {
                using var document = JsonDocument.Parse(content);
                var root = document.RootElement;

                if (root.ValueKind == JsonValueKind.String)
                    return root.GetString() ?? fallback;

                if (root.ValueKind == JsonValueKind.Object)
                {
                    if (root.TryGetProperty("errors", out var errors) &&
                        errors.ValueKind == JsonValueKind.Object)
                    {
                        var messages = new List<string>();

                        foreach (var error in errors.EnumerateObject())
                        {
                            if (error.Value.ValueKind != JsonValueKind.Array)
                                continue;

                            foreach (var message in error.Value.EnumerateArray())
                            {
                                if (message.ValueKind == JsonValueKind.String)
                                    messages.Add(message.GetString()!);
                            }
                        }

                        if (messages.Count > 0)
                            return string.Join(" ", messages);
                    }

                    foreach (var property in new[] { "detail", "message", "title" })
                    {
                        if (root.TryGetProperty(property, out var value) &&
                            value.ValueKind == JsonValueKind.String)
                        {
                            return value.GetString() ?? fallback;
                        }
                    }
                }

                return fallback;
            }
            catch (JsonException)
            {
                // Not JSON, so it is the plain text message from the API
                return content;
            }
        }
    }
}
