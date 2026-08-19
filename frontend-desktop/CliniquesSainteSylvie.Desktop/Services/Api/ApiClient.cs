using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using CliniquesSainteSylvie.Desktop.Models;

namespace CliniquesSainteSylvie.Desktop.Services.Api;

/// <summary>
/// Thin wrapper around the "api" named HttpClient (see App.xaml.cs for IHttpClientFactory
/// registration) that centralizes JSON (de)serialization and error handling. Every per-module
/// Api class (AuthApi, PatientsApi, ...) is built on top of this rather than using HttpClient
/// directly, so there is exactly one place that turns a non-2xx response into an ApiException.
///
/// BaseAddress is configured with a trailing slash and every call here uses a relative path
/// with NO leading slash (e.g. "patients?search=x") — that combination is required for
/// HttpClient's BaseAddress + relative-URI combining to behave correctly.
/// </summary>
public sealed class ApiClient(IHttpClientFactory httpClientFactory)
{
    private readonly HttpClient _client = httpClientFactory.CreateClient("api");

    public Task<T> GetAsync<T>(string path, CancellationToken ct = default) =>
        SendAsync<T>(new HttpRequestMessage(HttpMethod.Get, path), ct);

    public Task<T> PostAsync<T>(string path, object body, CancellationToken ct = default) =>
        SendAsync<T>(new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(body, options: JsonDefaults.Options) }, ct);

    public Task PostAsync(string path, object body, CancellationToken ct = default) =>
        SendAsync(new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(body, options: JsonDefaults.Options) }, ct);

    public Task<T> PutAsync<T>(string path, object body, CancellationToken ct = default) =>
        SendAsync<T>(new HttpRequestMessage(HttpMethod.Put, path) { Content = JsonContent.Create(body, options: JsonDefaults.Options) }, ct);

    public Task DeleteAsync(string path, CancellationToken ct = default) =>
        SendAsync(new HttpRequestMessage(HttpMethod.Delete, path), ct);

    public async Task<byte[]> GetBytesAsync(string path, CancellationToken ct = default)
    {
        using var response = await _client.SendAsync(new HttpRequestMessage(HttpMethod.Get, path), ct);
        if (!response.IsSuccessStatusCode)
        {
            throw new ApiException(response.StatusCode, await TryReadErrorAsync(response, ct));
        }

        return await response.Content.ReadAsByteArrayAsync(ct);
    }

    public async Task<T> SendAsync<T>(HttpRequestMessage request, CancellationToken ct = default)
    {
        using var response = await _client.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
        {
            throw new ApiException(response.StatusCode, await TryReadErrorAsync(response, ct));
        }

        var result = await response.Content.ReadFromJsonAsync<T>(JsonDefaults.Options, ct);
        return result ?? throw new ApiException(response.StatusCode, new ApiErrorResponse("Empty response body.", null));
    }

    public async Task SendAsync(HttpRequestMessage request, CancellationToken ct = default)
    {
        using var response = await _client.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
        {
            throw new ApiException(response.StatusCode, await TryReadErrorAsync(response, ct));
        }
    }

    private static async Task<ApiErrorResponse?> TryReadErrorAsync(HttpResponseMessage response, CancellationToken ct)
    {
        try
        {
            return await response.Content.ReadFromJsonAsync<ApiErrorResponse>(JsonDefaults.Options, ct);
        }
        catch
        {
            // Some 5xx bodies (or a debug HTML error page from a local dev server) won't match
            // the {message, errors} shape at all — fall back to a bare status-code exception.
            return null;
        }
    }
}
