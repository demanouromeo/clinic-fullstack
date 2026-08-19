using CliniquesSainteSylvie.Desktop.Models;

namespace CliniquesSainteSylvie.Desktop.Services.Auth;

/// <summary>
/// Holds the current in-memory token/user for the app's lifetime. The token is optionally
/// mirrored to disk (via ITokenStore) depending on the "stay signed in" choice made at login —
/// AuthorizationHandler reads CurrentToken fresh on every request, so a login/logout mid-run
/// takes effect immediately without reconstructing the HttpClient.
/// </summary>
public interface ISessionService
{
    string? CurrentToken { get; }
    UserDto? CurrentUser { get; }
    bool IsAuthenticated { get; }

    Task SetSessionAsync(string token, UserDto user, bool persist);
    void UpdateUser(UserDto user);
    Task<bool> TryRestoreAsync();
    Task ClearAsync();

    bool Can(string permission);
}
