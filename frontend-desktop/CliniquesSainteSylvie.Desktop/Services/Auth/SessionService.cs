using CliniquesSainteSylvie.Desktop.Models;

namespace CliniquesSainteSylvie.Desktop.Services.Auth;

public sealed class SessionService(ITokenStore tokenStore) : ISessionService
{
    public string? CurrentToken { get; private set; }
    public UserDto? CurrentUser { get; private set; }
    public bool IsAuthenticated => CurrentToken is not null;

    public async Task SetSessionAsync(string token, UserDto user, bool persist)
    {
        CurrentToken = token;
        CurrentUser = user;

        if (persist)
        {
            await tokenStore.SaveAsync(token);
        }
    }

    public void UpdateUser(UserDto user)
    {
        CurrentUser = user;
    }

    public async Task<bool> TryRestoreAsync()
    {
        var token = await tokenStore.LoadAsync();
        if (token is null)
        {
            return false;
        }

        CurrentToken = token;
        return true;
    }

    public async Task ClearAsync()
    {
        CurrentToken = null;
        CurrentUser = null;
        await tokenStore.ClearAsync();
    }

    public bool Can(string permission) => CurrentUser?.Permissions.Contains(permission) ?? false;
}
