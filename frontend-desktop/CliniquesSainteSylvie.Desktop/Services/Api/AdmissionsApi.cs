using CliniquesSainteSylvie.Desktop.Models;

namespace CliniquesSainteSylvie.Desktop.Services.Api;

/// <summary>
/// No delete endpoint exists here by design (AdmissionController never exposes one) — an
/// admission is append-only, ended via DischargeAsync rather than removed. Mirrors the
/// never-hard-delete-clinical-records convention.
/// </summary>
public sealed class AdmissionsApi(ApiClient client)
{
    public Task<PagedResult<AdmissionDto>> GetPageAsync(int page, string search, int perPage = 20, CancellationToken ct = default) =>
        client.GetAsync<PagedResult<AdmissionDto>>($"admissions?page={page}&per_page={perPage}&search={Uri.EscapeDataString(search)}", ct);

    public async Task<AdmissionDto> GetAsync(int id, CancellationToken ct = default)
    {
        var response = await client.GetAsync<DataEnvelope<AdmissionDto>>($"admissions/{id}", ct);
        return response.Data;
    }

    public async Task<AdmissionDto> CreateAsync(object payload, CancellationToken ct = default)
    {
        var response = await client.PostAsync<DataEnvelope<AdmissionDto>>("admissions", payload, ct);
        return response.Data;
    }

    public async Task<AdmissionDto> DischargeAsync(int id, object payload, CancellationToken ct = default)
    {
        var response = await client.PostAsync<DataEnvelope<AdmissionDto>>($"admissions/{id}/discharge", payload, ct);
        return response.Data;
    }

    public async Task<AdmissionDto> AddNoteAsync(int id, object payload, CancellationToken ct = default)
    {
        var response = await client.PostAsync<DataEnvelope<AdmissionDto>>($"admissions/{id}/notes", payload, ct);
        return response.Data;
    }

    private sealed record DataEnvelope<T>(T Data);
}
