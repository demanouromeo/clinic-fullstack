using CommunityToolkit.Mvvm.Input;
using CliniquesSainteSylvie.Desktop.Common;
using CliniquesSainteSylvie.Desktop.Models;
using CliniquesSainteSylvie.Desktop.Services.Api;
using CliniquesSainteSylvie.Desktop.Services.Auth;
using CliniquesSainteSylvie.Desktop.Services.Dialogs;
using CliniquesSainteSylvie.Desktop.ViewModels.Common;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Billing;

public sealed partial class InvoicesViewModel(InvoicesApi invoicesApi, IDialogService dialogService, ISessionService session)
    : PagedListViewModelBase<InvoiceDto>
{
    public bool CanManage => session.Can(Permissions.InvoicesManage);

    protected override Task<PagedResult<InvoiceDto>> FetchPageAsync(int page, string search, CancellationToken ct) =>
        invoicesApi.GetPageAsync(page, search, ct: ct);

    [RelayCommand]
    private async Task OpenCreateAsync()
    {
        var result = dialogService.ShowDialog<InvoiceFormViewModel>(vm => vm.Initialize());
        if (result == true)
        {
            await LoadAsync();
        }
    }

    [RelayCommand]
    private async Task OpenDetailAsync(InvoiceDto invoice)
    {
        dialogService.ShowDialog<InvoiceDetailViewModel>(vm => vm.Initialize(invoice.Id));
        await LoadAsync();
    }
}
