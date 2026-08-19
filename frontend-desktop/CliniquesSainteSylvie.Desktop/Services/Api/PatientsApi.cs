using CliniquesSainteSylvie.Desktop.Models;

namespace CliniquesSainteSylvie.Desktop.Services.Api;

public sealed class PatientsApi(ApiClient client)
{
    public Task<PagedResult<PatientDto>> GetPageAsync(int page, string search, int perPage = 20, CancellationToken ct = default) =>
        client.GetAsync<PagedResult<PatientDto>>($"patients?page={page}&per_page={perPage}&search={Uri.EscapeDataString(search)}", ct);

    public async Task<List<PatientDto>> SearchAsync(string query, int perPage = 8, CancellationToken ct = default)
    {
        var result = await client.GetAsync<PagedResult<PatientDto>>($"patients?search={Uri.EscapeDataString(query)}&per_page={perPage}", ct);
        return result.Data;
    }

    public async Task<PatientDto> GetAsync(int id, CancellationToken ct = default)
    {
        var response = await client.GetAsync<DataEnvelope<PatientDto>>($"patients/{id}", ct);
        return response.Data;
    }

    public async Task<PatientDto> CreateAsync(object payload, CancellationToken ct = default)
    {
        var response = await client.PostAsync<DataEnvelope<PatientDto>>("patients", payload, ct);
        return response.Data;
    }

    public async Task<PatientDto> UpdateAsync(int id, object payload, CancellationToken ct = default)
    {
        var response = await client.PutAsync<DataEnvelope<PatientDto>>($"patients/{id}", payload, ct);
        return response.Data;
    }

    private sealed record DataEnvelope<T>(T Data);
}
