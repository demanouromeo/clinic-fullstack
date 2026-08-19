using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace CliniquesSainteSylvie.Desktop.Services.Auth;

/// <summary>
/// Persists the desktop access token DPAPI-encrypted under %LOCALAPPDATA%, scoped to the
/// current Windows account (DataProtectionScope.CurrentUser) — relevant on a shared
/// reception PC where multiple staff may use different Windows logins.
/// </summary>
public sealed class DpapiTokenStore : ITokenStore
{
    private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("CliniquesSainteSylvie.Desktop.Token.v1");

    private readonly string _filePath;

    public DpapiTokenStore()
    {
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "CliniquesSainteSylvie");
        Directory.CreateDirectory(folder);
        _filePath = Path.Combine(folder, "token.dat");
    }

    public async Task SaveAsync(string token)
    {
        var protectedBytes = ProtectedData.Protect(Encoding.UTF8.GetBytes(token), Entropy, DataProtectionScope.CurrentUser);
        await File.WriteAllBytesAsync(_filePath, protectedBytes);
    }

    public async Task<string?> LoadAsync()
    {
        if (!File.Exists(_filePath))
        {
            return null;
        }

        try
        {
            var protectedBytes = await File.ReadAllBytesAsync(_filePath);
            var bytes = ProtectedData.Unprotect(protectedBytes, Entropy, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(bytes);
        }
        catch (CryptographicException)
        {
            // Token was written by a different Windows account or is corrupted — treat as absent.
            await ClearAsync();
            return null;
        }
    }

    public Task ClearAsync()
    {
        if (File.Exists(_filePath))
        {
            File.Delete(_filePath);
        }

        return Task.CompletedTask;
    }
}
