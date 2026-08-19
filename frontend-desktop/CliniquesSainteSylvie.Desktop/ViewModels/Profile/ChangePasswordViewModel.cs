using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CliniquesSainteSylvie.Desktop.Services.Api;
using CliniquesSainteSylvie.Desktop.ViewModels.Common;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Profile;

public sealed partial class ChangePasswordViewModel(AuthApi authApi) : DialogViewModelBase
{
    [ObservableProperty]
    private string _currentPassword = string.Empty;

    [ObservableProperty]
    private string _newPassword = string.Empty;

    [ObservableProperty]
    private string _confirmPassword = string.Empty;

    [ObservableProperty]
    private bool _success;

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrEmpty(CurrentPassword))
        {
            ErrorMessage = "Veuillez indiquer votre mot de passe actuel.";
            return;
        }

        if (NewPassword.Length < 8)
        {
            ErrorMessage = "Le nouveau mot de passe doit contenir au moins 8 caractères.";
            return;
        }

        if (NewPassword != ConfirmPassword)
        {
            ErrorMessage = "Les mots de passe ne correspondent pas.";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            await authApi.UpdatePasswordAsync(CurrentPassword, NewPassword, ConfirmPassword);
            Success = true;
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
    private void Close() => RequestClose(Success);
}
