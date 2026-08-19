using CommunityToolkit.Mvvm.Input;
using CliniquesSainteSylvie.Desktop.Models;
using CliniquesSainteSylvie.Desktop.Services.Api;
using CliniquesSainteSylvie.Desktop.Services.Auth;
using CliniquesSainteSylvie.Desktop.Services.Dialogs;
using CliniquesSainteSylvie.Desktop.ViewModels.Common;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Users;

public sealed partial class UsersViewModel(UsersApi usersApi, IDialogService dialogService, ISessionService session)
    : PagedListViewModelBase<UserDto>
{
    public int? CurrentUserId => session.CurrentUser?.Id;

    protected override Task<PagedResult<UserDto>> FetchPageAsync(int page, string search, CancellationToken ct) =>
        usersApi.GetPageAsync(page, search, ct: ct);

    [RelayCommand]
    private async Task OpenCreateAsync()
    {
        var result = dialogService.ShowDialog<UserFormViewModel>(vm => vm.InitializeForCreate());
        if (result == true)
        {
            await LoadAsync();
        }
    }

    [RelayCommand]
    private async Task OpenEditAsync(UserDto user)
    {
        var result = dialogService.ShowDialog<UserFormViewModel>(vm => vm.InitializeForEdit(user));
        if (result == true)
        {
            await LoadAsync();
        }
    }

    [RelayCommand]
    private async Task ToggleActiveAsync(UserDto user)
    {
        IsBusy = true;
        ErrorMessage = null;

        try
        {
            if (user.IsActive)
            {
                await usersApi.DeactivateAsync(user.Id);
            }
            else
            {
                await usersApi.ActivateAsync(user.Id);
            }

            await LoadAsync();
        }
        catch (Exception ex)
        {
            ApplyServerError(ex);
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task DeleteAsync(UserDto user)
    {
        var confirmed = System.Windows.MessageBox.Show(
            $"Supprimer définitivement {user.Name} ? Cette action est irréversible.",
            "Confirmer la suppression",
            System.Windows.MessageBoxButton.YesNo,
            System.Windows.MessageBoxImage.Warning) == System.Windows.MessageBoxResult.Yes;

        if (!confirmed)
        {
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            await usersApi.DeleteAsync(user.Id);
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ApplyServerError(ex);
            IsBusy = false;
        }
    }
}
