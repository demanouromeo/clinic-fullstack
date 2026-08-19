using CommunityToolkit.Mvvm.Input;
using CliniquesSainteSylvie.Desktop.Common;
using CliniquesSainteSylvie.Desktop.Models;
using CliniquesSainteSylvie.Desktop.Services.Api;
using CliniquesSainteSylvie.Desktop.Services.Auth;
using CliniquesSainteSylvie.Desktop.Services.Dialogs;
using CliniquesSainteSylvie.Desktop.ViewModels.Common;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Consultations;

public sealed partial class ConsultationsViewModel(ConsultationsApi consultationsApi, IDialogService dialogService, ISessionService session)
    : PagedListViewModelBase<ConsultationDto>
{
    public bool CanManage => session.Can(Permissions.ConsultationsManage);

    protected override Task<PagedResult<ConsultationDto>> FetchPageAsync(int page, string search, CancellationToken ct) =>
        consultationsApi.GetPageAsync(page, search, ct: ct);

    [RelayCommand]
    private async Task OpenCreateAsync()
    {
        var result = dialogService.ShowDialog<ConsultationFormViewModel>(vm => vm.Initialize());
        if (result == true)
        {
            await LoadAsync();
        }
    }
}
