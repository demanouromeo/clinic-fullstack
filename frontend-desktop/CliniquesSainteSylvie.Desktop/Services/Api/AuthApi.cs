using CliniquesSainteSylvie.Desktop.Models;

namespace CliniquesSainteSylvie.Desktop.Services.Api;

public sealed class AuthApi(ApiClient client)
{
    public Task<DesktopLoginResponse> DesktopLoginAsync(string email, string password, CancellationToken ct = default) =>
        client.PostAsync<DesktopLoginResponse>("desktop/login", new { email, password }, ct);

    public Task DesktopLogoutAsync(CancellationToken ct = default) =>
        client.PostAsync("desktop/logout", new { }, ct);

    public async Task<UserDto> MeAsync(CancellationToken ct = default)
    {
        var response = await client.GetAsync<MeResponse>("me", ct);
        return response.Data;
    }

    public async Task<UserDto> UpdateProfileAsync(string name, string email, string? phone, CancellationToken ct = default)
    {
        var response = await client.PutAsync<MeResponse>("me", new { name, email, phone }, ct);
        return response.Data;
    }

    public Task UpdatePasswordAsync(string currentPassword, string password, string passwordConfirmation, CancellationToken ct = default) =>
        client.PutAsync<MessageResponse>("me/password", new { current_password = currentPassword, password, password_confirmation = passwordConfirmation }, ct);

    private sealed record MessageResponse(string Message);

    private sealed record MeResponse(UserDto Data);
}
