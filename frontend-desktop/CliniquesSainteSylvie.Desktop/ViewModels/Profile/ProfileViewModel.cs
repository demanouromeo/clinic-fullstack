using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CliniquesSainteSylvie.Desktop.Models;
using CliniquesSainteSylvie.Desktop.Services.Auth;
using CliniquesSainteSylvie.Desktop.Services.Dialogs;
using CliniquesSainteSylvie.Desktop.ViewModels.Common;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Profile;

/// <summary>Mirrors ProfilePage.jsx — read-only display of the signed-in user's own details.</summary>
public sealed partial class ProfileViewModel(ISessionService session, IDialogService dialogService) : ViewModelBase
{
    [ObservableProperty]
    private UserDto? _user;

    [RelayCommand]
    private void Load() => User = session.CurrentUser;

    [RelayCommand]
    private void OpenEditDetails()
    {
        if (dialogService.ShowDialog<ProfileEditViewModel>(vm => vm.Initialize(session.CurrentUser)) == true)
        {
            User = session.CurrentUser;
        }
    }

    [RelayCommand]
    private void OpenChangePassword() => dialogService.ShowDialog<ChangePasswordViewModel>();
}
