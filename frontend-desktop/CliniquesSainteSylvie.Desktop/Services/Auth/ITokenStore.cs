namespace CliniquesSainteSylvie.Desktop.Services.Auth;

public interface ITokenStore
{
    Task SaveAsync(string token);
    Task<string?> LoadAsync();
    Task ClearAsync();
}
