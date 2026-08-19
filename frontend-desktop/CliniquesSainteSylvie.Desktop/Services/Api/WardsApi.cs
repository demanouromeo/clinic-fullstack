using CliniquesSainteSylvie.Desktop.Models;

namespace CliniquesSainteSylvie.Desktop.Services.Api;

/// <summary>
/// GET /wards is unpaginated (WardController::index uses ->get(), not ->paginate()) and always
/// filters to is_active by default — a "deleted" ward (see DeactivateAsync) simply drops out of
/// this list rather than being destroyed, matching the never-hard-delete catalog convention.
/// </summary>
public sealed class WardsApi(ApiClient client)
{
    public async Task<List<WardDto>> GetAllAsync(string search = "", CancellationToken ct = default)
    {
        var response = await client.GetAsync<DataEnvelope<List<WardDto>>>($"wards?search={Uri.EscapeDataString(search)}", ct);
        return response.Data;
    }

    public async Task<WardDto> GetAsync(int id, CancellationToken ct = default)
    {
        var response = await client.GetAsync<DataEnvelope<WardDto>>($"wards/{id}", ct);
        return response.Data;
    }

    public async Task<WardDto> CreateAsync(object payload, CancellationToken ct = default)
    {
        var response = await client.PostAsync<DataEnvelope<WardDto>>("wards", payload, ct);
        return response.Data;
    }

    public async Task<WardDto> UpdateAsync(int id, object payload, CancellationToken ct = default)
    {
        var response = await client.PutAsync<DataEnvelope<WardDto>>($"wards/{id}", payload, ct);
        return response.Data;
    }

    public Task DeactivateAsync(int id, CancellationToken ct = default) =>
        client.DeleteAsync($"wards/{id}", ct);

    private sealed record DataEnvelope<T>(T Data);
}
