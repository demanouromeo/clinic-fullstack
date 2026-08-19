using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using CliniquesSainteSylvie.Desktop.ViewModels.Auth;
using CliniquesSainteSylvie.Desktop.ViewModels.Shell;

namespace CliniquesSainteSylvie.Desktop.ViewModels;

/// <summary>
/// Root content switcher for the single top-level window: CurrentView is either a
/// LoginViewModel (DataTemplate -> LoginView) or a ShellViewModel (DataTemplate -> ShellView).
/// A fresh LoginViewModel/ShellViewModel is resolved from DI on each transition rather than
/// reused, so no state leaks from one signed-in user to the next on a shared PC.
/// </summary>
public sealed partial class MainWindowViewModel(IServiceProvider serviceProvider) : ObservableObject
{
    [ObservableProperty]
    private object? _currentView;

    public void ShowLogin()
    {
        var login = serviceProvider.GetRequiredService<LoginViewModel>();
        login.LoginSucceeded += (_, _) => ShowShell();
        CurrentView = login;
    }

    public void ShowShell()
    {
        var shell = serviceProvider.GetRequiredService<ShellViewModel>();
        shell.LoggedOut += (_, _) => ShowLogin();
        CurrentView = shell;
    }
}
