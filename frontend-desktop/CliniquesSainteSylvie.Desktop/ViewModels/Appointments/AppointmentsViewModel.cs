using CommunityToolkit.Mvvm.Input;
using CliniquesSainteSylvie.Desktop.Common;
using CliniquesSainteSylvie.Desktop.Models;
using CliniquesSainteSylvie.Desktop.Services.Api;
using CliniquesSainteSylvie.Desktop.Services.Auth;
using CliniquesSainteSylvie.Desktop.Services.Dialogs;
using CliniquesSainteSylvie.Desktop.ViewModels.Common;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Appointments;

public sealed partial class AppointmentsViewModel(AppointmentsApi appointmentsApi, IDialogService dialogService, ISessionService session)
    : PagedListViewModelBase<AppointmentDto>
{
    public bool CanManage => session.Can(Permissions.AppointmentsManage);

    protected override Task<PagedResult<AppointmentDto>> FetchPageAsync(int page, string search, CancellationToken ct) =>
        appointmentsApi.GetPageAsync(page, search, ct: ct);

    [RelayCommand]
    private async Task OpenCreateAsync()
    {
        var result = dialogService.ShowDialog<AppointmentFormViewModel>(vm => vm.Initialize());
        if (result == true)
        {
            await LoadAsync();
        }
    }
}
