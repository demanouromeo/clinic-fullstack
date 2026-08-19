using CliniquesSainteSylvie.Desktop.Models;

namespace CliniquesSainteSylvie.Desktop.Services.Api;

public sealed class UsersApi(ApiClient client)
{
    public Task<PagedResult<UserDto>> GetPageAsync(int page, string search, int perPage = 20, CancellationToken ct = default) =>
        client.GetAsync<PagedResult<UserDto>>($"users?page={page}&per_page={perPage}&search={Uri.EscapeDataString(search)}", ct);

    public async Task<UserDto> CreateAsync(object payload, CancellationToken ct = default)
    {
        var response = await client.PostAsync<DataEnvelope<UserDto>>("users", payload, ct);
        return response.Data;
    }

    public async Task<UserDto> UpdateAsync(int id, object payload, CancellationToken ct = default)
    {
        var response = await client.PutAsync<DataEnvelope<UserDto>>($"users/{id}", payload, ct);
        return response.Data;
    }

    public Task DeleteAsync(int id, CancellationToken ct = default) =>
        client.DeleteAsync($"users/{id}", ct);

    public async Task<UserDto> ActivateAsync(int id, CancellationToken ct = default)
    {
        var response = await client.PostAsync<DataEnvelope<UserDto>>($"users/{id}/activate", new { }, ct);
        return response.Data;
    }

    public async Task<UserDto> DeactivateAsync(int id, CancellationToken ct = default)
    {
        var response = await client.PostAsync<DataEnvelope<UserDto>>($"users/{id}/deactivate", new { }, ct);
        return response.Data;
    }

    private sealed record DataEnvelope<T>(T Data);
}
