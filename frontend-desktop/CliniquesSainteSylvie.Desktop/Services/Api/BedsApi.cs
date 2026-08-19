using CliniquesSainteSylvie.Desktop.Models;

namespace CliniquesSainteSylvie.Desktop.Services.Api;

public sealed class BedsApi(ApiClient client)
{
    public async Task<List<BedDto>> GetAllAsync(string? status = null, int? wardId = null, CancellationToken ct = default)
    {
        var query = new List<string>();
        if (!string.IsNullOrEmpty(status))
        {
            query.Add($"status={Uri.EscapeDataString(status)}");
        }

        if (wardId is int id)
        {
            query.Add($"ward_id={id}");
        }

        var qs = query.Count > 0 ? "?" + string.Join("&", query) : string.Empty;
        var response = await client.GetAsync<DataEnvelope<List<BedDto>>>($"beds{qs}", ct);
        return response.Data;
    }

    public async Task<BedDto> CreateAsync(object payload, CancellationToken ct = default)
    {
        var response = await client.PostAsync<DataEnvelope<BedDto>>("beds", payload, ct);
        return response.Data;
    }

    public async Task<BedDto> UpdateAsync(int id, object payload, CancellationToken ct = default)
    {
        var response = await client.PutAsync<DataEnvelope<BedDto>>($"beds/{id}", payload, ct);
        return response.Data;
    }

    private sealed record DataEnvelope<T>(T Data);
}
