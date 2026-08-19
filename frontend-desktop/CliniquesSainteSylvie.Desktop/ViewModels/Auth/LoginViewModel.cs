using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CliniquesSainteSylvie.Desktop.Services.Api;
using CliniquesSainteSylvie.Desktop.Services.Auth;
using CliniquesSainteSylvie.Desktop.ViewModels.Common;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Auth;

public sealed partial class LoginViewModel(AuthApi authApi, ISessionService session) : ViewModelBase
{
    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private bool _stayConnected = true;

    /// <summary>Raised after a successful login so the app shell can swap to the authenticated view.</summary>
    public event EventHandler? LoginSucceeded;

    [RelayCommand]
    private async Task LoginAsync()
    {
        ErrorMessage = null;
        IsBusy = true;

        try
        {
            var response = await authApi.DesktopLoginAsync(Email.Trim(), Password);
            await session.SetSessionAsync(response.Token, response.Data, StayConnected);
            Password = string.Empty;
            LoginSucceeded?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            ApplyServerError(ex);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private static void OpenWebResetPassword()
    {
        // Password reset is web-only for v1 — the emailed-token flow already exists end to end
        // on the web app, no need to duplicate it natively. See CLAUDE.md's FRONTEND_URL.
        Process.Start(new ProcessStartInfo("http://localhost:5173/forgot-password") { UseShellExecute = true });
    }
}
