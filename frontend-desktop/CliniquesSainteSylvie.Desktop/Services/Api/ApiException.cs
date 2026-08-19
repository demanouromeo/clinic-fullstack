using System.Net;
using CliniquesSainteSylvie.Desktop.Models;

namespace CliniquesSainteSylvie.Desktop.Services.Api;

/// <summary>
/// Thrown by <see cref="ApiClient"/> for any non-2xx response. Carries the parsed Laravel
/// error body (when the response body matched the {message, errors} shape) so ViewModels
/// can surface field-level validation errors identically to client-side DataAnnotations.
/// </summary>
public sealed class ApiException(HttpStatusCode statusCode, ApiErrorResponse? error) : Exception(error?.Message ?? $"API request failed with {(int)statusCode}")
{
    public HttpStatusCode StatusCode { get; } = statusCode;
    public ApiErrorResponse? Error { get; } = error;
}
