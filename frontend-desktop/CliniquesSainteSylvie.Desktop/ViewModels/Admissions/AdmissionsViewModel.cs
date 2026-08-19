using CommunityToolkit.Mvvm.Input;
using CliniquesSainteSylvie.Desktop.Common;
using CliniquesSainteSylvie.Desktop.Models;
using CliniquesSainteSylvie.Desktop.Services.Api;
using CliniquesSainteSylvie.Desktop.Services.Auth;
using CliniquesSainteSylvie.Desktop.Services.Dialogs;
using CliniquesSainteSylvie.Desktop.ViewModels.Common;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Admissions;

public sealed partial class AdmissionsViewModel(AdmissionsApi admissionsApi, IDialogService dialogService, ISessionService session)
    : PagedListViewModelBase<AdmissionDto>
{
    public bool CanManage => session.Can(Permissions.AdmissionsManage);

    protected override Task<PagedResult<AdmissionDto>> FetchPageAsync(int page, string search, CancellationToken ct) =>
        admissionsApi.GetPageAsync(page, search, ct: ct);

    [RelayCommand]
    private async Task OpenCreateAsync()
    {
        var result = dialogService.ShowDialog<AdmissionFormViewModel>(vm => vm.Initialize());
        if (result == true)
        {
            await LoadAsync();
        }
    }

    [RelayCommand]
    private async Task OpenDetailAsync(AdmissionDto admission)
    {
        dialogService.ShowDialog<AdmissionDetailViewModel>(vm => vm.Initialize(admission.Id));
        await LoadAsync();
    }
}
