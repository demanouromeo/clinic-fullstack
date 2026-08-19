using CommunityToolkit.Mvvm.Input;
using CliniquesSainteSylvie.Desktop.Common;
using CliniquesSainteSylvie.Desktop.Models;
using CliniquesSainteSylvie.Desktop.Services.Api;
using CliniquesSainteSylvie.Desktop.Services.Auth;
using CliniquesSainteSylvie.Desktop.Services.Dialogs;
using CliniquesSainteSylvie.Desktop.ViewModels.Common;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Patients;

public sealed partial class PatientsViewModel(PatientsApi patientsApi, IDialogService dialogService, ISessionService session)
    : PagedListViewModelBase<PatientDto>
{
    public bool CanManage => session.Can(Permissions.PatientsManage);

    protected override Task<PagedResult<PatientDto>> FetchPageAsync(int page, string search, CancellationToken ct) =>
        patientsApi.GetPageAsync(page, search, ct: ct);

    [RelayCommand]
    private async Task OpenCreateAsync()
    {
        var result = dialogService.ShowDialog<PatientFormViewModel>(vm => vm.InitializeForCreate());
        if (result == true)
        {
            await LoadAsync();
        }
    }

    [RelayCommand]
    private async Task OpenEditAsync(PatientDto patient)
    {
        var result = dialogService.ShowDialog<PatientFormViewModel>(vm => vm.InitializeForEdit(patient));
        if (result == true)
        {
            await LoadAsync();
        }
    }

    [RelayCommand]
    private void OpenDetail(PatientDto patient) =>
        dialogService.ShowDialog<PatientDetailViewModel>(vm => vm.Initialize(patient));
}
