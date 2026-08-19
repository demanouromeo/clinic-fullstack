using CliniquesSainteSylvie.Desktop.Models;

namespace CliniquesSainteSylvie.Desktop.Services.Api;

public sealed class ConsultationsApi(ApiClient client)
{
    public Task<PagedResult<ConsultationDto>> GetPageAsync(int page, string search, int perPage = 20, CancellationToken ct = default) =>
        client.GetAsync<PagedResult<ConsultationDto>>($"consultations?page={page}&per_page={perPage}&search={Uri.EscapeDataString(search)}", ct);

    public Task<PagedResult<ConsultationDto>> GetForPatientAsync(int patientId, CancellationToken ct = default) =>
        client.GetAsync<PagedResult<ConsultationDto>>($"consultations?patient_id={patientId}&per_page=100", ct);

    public async Task<ConsultationDto> CreateAsync(object payload, CancellationToken ct = default)
    {
        var response = await client.PostAsync<DataEnvelope<ConsultationDto>>("consultations", payload, ct);
        return response.Data;
    }

    private sealed record DataEnvelope<T>(T Data);
}
