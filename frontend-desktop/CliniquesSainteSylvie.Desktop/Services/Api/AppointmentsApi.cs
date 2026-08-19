using CliniquesSainteSylvie.Desktop.Models;

namespace CliniquesSainteSylvie.Desktop.Services.Api;

public sealed class AppointmentsApi(ApiClient client)
{
    public Task<PagedResult<AppointmentDto>> GetPageAsync(int page, string search, int perPage = 20, CancellationToken ct = default) =>
        client.GetAsync<PagedResult<AppointmentDto>>($"appointments?page={page}&per_page={perPage}&search={Uri.EscapeDataString(search)}", ct);

    public Task<PagedResult<AppointmentDto>> GetForPatientAsync(int patientId, CancellationToken ct = default) =>
        client.GetAsync<PagedResult<AppointmentDto>>($"appointments?patient_id={patientId}&per_page=100", ct);

    public async Task<AppointmentDto> CreateAsync(object payload, CancellationToken ct = default)
    {
        var response = await client.PostAsync<DataEnvelope<AppointmentDto>>("appointments", payload, ct);
        return response.Data;
    }

    private sealed record DataEnvelope<T>(T Data);
}
