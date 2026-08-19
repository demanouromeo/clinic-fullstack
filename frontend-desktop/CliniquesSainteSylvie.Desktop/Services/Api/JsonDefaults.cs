using System.Text.Json;
using System.Text.Json.Serialization;

namespace CliniquesSainteSylvie.Desktop.Services.Api;

/// <summary>
/// Single shared JSON configuration for all API traffic: maps PascalCase C# DTOs onto
/// Laravel's snake_case JSON with zero per-property [JsonPropertyName] attributes.
/// </summary>
public static class JsonDefaults
{
    public static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
        // Laravel's decimal-cast columns (e.g. consultations.temperature_c/weight_kg/height_cm)
        // serialize as JSON strings, not numbers, since the Eloquent models have no explicit cast.
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
    };
}
