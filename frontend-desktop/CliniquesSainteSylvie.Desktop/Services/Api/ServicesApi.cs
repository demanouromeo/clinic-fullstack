using CliniquesSainteSylvie.Desktop.Models;

namespace CliniquesSainteSylvie.Desktop.Services.Api;

public sealed class ServicesApi(ApiClient client)
{
    public Task<List<ServiceDto>> GetAllAsync(string search = "", CancellationToken ct = default) =>
        GetAllInternalAsync(search, ct);

    private async Task<List<ServiceDto>> GetAllInternalAsync(string search, CancellationToken ct)
    {
        var response = await client.GetAsync<DataEnvelope<List<ServiceDto>>>($"services?search={Uri.EscapeDataString(search)}", ct);
        return response.Data;
    }

    public async Task<ServiceDto> CreateAsync(object payload, CancellationToken ct = default)
    {
        var response = await client.PostAsync<DataEnvelope<ServiceDto>>("services", payload, ct);
        return response.Data;
    }

    public async Task<ServiceDto> UpdateAsync(int id, object payload, CancellationToken ct = default)
    {
        var response = await client.PutAsync<DataEnvelope<ServiceDto>>($"services/{id}", payload, ct);
        return response.Data;
    }

    private sealed record DataEnvelope<T>(T Data);
}
