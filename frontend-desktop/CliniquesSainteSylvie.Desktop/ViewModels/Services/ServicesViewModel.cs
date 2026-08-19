using System.Collections.ObjectModel;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CliniquesSainteSylvie.Desktop.Common;
using CliniquesSainteSylvie.Desktop.Models;
using CliniquesSainteSylvie.Desktop.Services.Api;
using CliniquesSainteSylvie.Desktop.Services.Auth;
using CliniquesSainteSylvie.Desktop.Services.Dialogs;
using CliniquesSainteSylvie.Desktop.ViewModels.Common;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Services;

/// <summary>
/// Unlike the other list pages, GET /services returns the full unpaginated set (mirrors
/// ServicesPage.jsx and ServiceController::index, which .get()s rather than .paginate()s) —
/// so this doesn't derive from PagedListViewModelBase.
/// </summary>
public sealed partial class ServicesViewModel : ViewModelBase
{
    private readonly ServicesApi _servicesApi;
    private readonly IDialogService _dialogService;
    private readonly ISessionService _session;
    private readonly DispatcherTimer _searchDebounce;

    [ObservableProperty]
    private ObservableCollection<ServiceDto> _items = [];

    [ObservableProperty]
    private string _searchText = string.Empty;

    public bool CanManage => _session.Can(Permissions.ServicesManage);

    public ServicesViewModel(ServicesApi servicesApi, IDialogService dialogService, ISessionService session)
    {
        _servicesApi = servicesApi;
        _dialogService = dialogService;
        _session = session;

        _searchDebounce = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(400) };
        _searchDebounce.Tick += async (_, _) =>
        {
            _searchDebounce.Stop();
            await LoadAsync();
        };
    }

    partial void OnSearchTextChanged(string value)
    {
        _searchDebounce.Stop();
        _searchDebounce.Start();
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        IsBusy = true;
        ErrorMessage = null;

        try
        {
            var services = await _servicesApi.GetAllAsync(SearchText);
            Items = new ObservableCollection<ServiceDto>(services);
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
    private async Task OpenCreateAsync()
    {
        var result = _dialogService.ShowDialog<ServiceFormViewModel>(vm => vm.InitializeForCreate());
        if (result == true)
        {
            await LoadAsync();
        }
    }

    [RelayCommand]
    private async Task OpenEditAsync(ServiceDto service)
    {
        var result = _dialogService.ShowDialog<ServiceFormViewModel>(vm => vm.InitializeForEdit(service));
        if (result == true)
        {
            await LoadAsync();
        }
    }
}
