using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CliniquesSainteSylvie.Desktop.Models;
using CliniquesSainteSylvie.Desktop.Services.Api;
using CliniquesSainteSylvie.Desktop.Services.Auth;
using CliniquesSainteSylvie.Desktop.ViewModels.Common;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Profile;

public sealed partial class ProfileEditViewModel(AuthApi authApi, ISessionService session) : DialogViewModelBase
{
    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string? _phone;

    public void Initialize(UserDto? user)
    {
        Name = user?.Name ?? string.Empty;
        Email = user?.Email ?? string.Empty;
        Phone = user?.Phone;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Email))
        {
            ErrorMessage = "Le nom et l'e-mail sont obligatoires.";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            var updated = await authApi.UpdateProfileAsync(Name.Trim(), Email.Trim(), string.IsNullOrWhiteSpace(Phone) ? null : Phone);
            session.UpdateUser(updated);
            RequestClose(true);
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
    private void Cancel() => RequestClose(false);
}
