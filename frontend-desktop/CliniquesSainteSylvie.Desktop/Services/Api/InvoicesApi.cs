using CliniquesSainteSylvie.Desktop.Models;

namespace CliniquesSainteSylvie.Desktop.Services.Api;

public sealed class InvoicesApi(ApiClient client)
{
    public Task<PagedResult<InvoiceDto>> GetPageAsync(int page, string search, int perPage = 20, CancellationToken ct = default) =>
        client.GetAsync<PagedResult<InvoiceDto>>($"invoices?page={page}&per_page={perPage}&search={Uri.EscapeDataString(search)}", ct);

    public Task<PagedResult<InvoiceDto>> GetForPatientAsync(int patientId, CancellationToken ct = default) =>
        client.GetAsync<PagedResult<InvoiceDto>>($"invoices?patient_id={patientId}&per_page=100", ct);

    public async Task<InvoiceDto> GetAsync(int id, CancellationToken ct = default)
    {
        var response = await client.GetAsync<DataEnvelope<InvoiceDto>>($"invoices/{id}", ct);
        return response.Data;
    }

    public async Task<InvoiceDto> CreateAsync(object payload, CancellationToken ct = default)
    {
        var response = await client.PostAsync<DataEnvelope<InvoiceDto>>("invoices", payload, ct);
        return response.Data;
    }

    public async Task<InvoiceDto> RecordPaymentAsync(int invoiceId, object payload, CancellationToken ct = default)
    {
        var response = await client.PostAsync<DataEnvelope<InvoiceDto>>($"invoices/{invoiceId}/payments", payload, ct);
        return response.Data;
    }

    public Task<byte[]> GetPdfBytesAsync(int invoiceId, CancellationToken ct = default) =>
        client.GetBytesAsync($"invoices/{invoiceId}/pdf", ct);

    private sealed record DataEnvelope<T>(T Data);
}
