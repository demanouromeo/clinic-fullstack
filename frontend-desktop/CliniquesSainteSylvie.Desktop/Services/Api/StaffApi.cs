using CliniquesSainteSylvie.Desktop.Models;

namespace CliniquesSainteSylvie.Desktop.Services.Api;

public sealed class StaffApi(ApiClient client)
{
    public Task<List<StaffDto>> GetAsync(string? role = null, CancellationToken ct = default) =>
        client.GetAsync<List<StaffDto>>(role is null ? "staff" : $"staff?role={Uri.EscapeDataString(role)}", ct);
}
