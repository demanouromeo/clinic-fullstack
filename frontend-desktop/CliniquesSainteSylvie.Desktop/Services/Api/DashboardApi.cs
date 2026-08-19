using CliniquesSainteSylvie.Desktop.Models;

namespace CliniquesSainteSylvie.Desktop.Services.Api;

public sealed class DashboardApi(ApiClient client)
{
    public Task<DashboardDto> GetAsync(CancellationToken ct = default) =>
        client.GetAsync<DashboardDto>("dashboard", ct);
}
