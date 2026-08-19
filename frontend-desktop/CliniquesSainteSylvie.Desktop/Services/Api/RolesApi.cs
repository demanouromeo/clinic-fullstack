namespace CliniquesSainteSylvie.Desktop.Services.Api;

public sealed class RolesApi(ApiClient client)
{
    public Task<List<string>> GetAllAsync(CancellationToken ct = default) =>
        client.GetAsync<List<string>>("roles", ct);
}
