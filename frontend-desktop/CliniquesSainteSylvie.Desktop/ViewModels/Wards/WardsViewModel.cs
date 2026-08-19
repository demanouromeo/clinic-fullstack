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

namespace CliniquesSainteSylvie.Desktop.ViewModels.Wards;

/// <summary>
/// GET /wards is unpaginated (mirrors WardController::index's ->get()), same shape as
/// ServicesViewModel — not PagedListViewModelBase.
/// </summary>
public sealed partial class WardsViewModel : ViewModelBase
{
    private readonly WardsApi _wardsApi;
    private readonly IDialogService _dialogService;
    private readonly ISessionService _session;
    private readonly DispatcherTimer _searchDebounce;

    [ObservableProperty]
    private ObservableCollection<WardDto> _items = [];

    [ObservableProperty]
    private string _searchText = string.Empty;

    public bool CanManage => _session.Can(Permissions.WardsManage);

    public WardsViewModel(WardsApi wardsApi, IDialogService dialogService, ISessionService session)
    {
        _wardsApi = wardsApi;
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
            var wards = await _wardsApi.GetAllAsync(SearchText);
            Items = new ObservableCollection<WardDto>(wards);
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
        var result = _dialogService.ShowDialog<WardFormViewModel>(vm => vm.InitializeForCreate());
        if (result == true)
        {
            await LoadAsync();
        }
    }

    [RelayCommand]
    private async Task OpenEditAsync(WardDto ward)
    {
        var result = _dialogService.ShowDialog<WardFormViewModel>(vm => vm.InitializeForEdit(ward));
        if (result == true)
        {
            await LoadAsync();
        }
    }

    [RelayCommand]
    private async Task OpenBedsAsync(WardDto ward)
    {
        _dialogService.ShowDialog<BedsManagementViewModel>(vm => vm.Initialize(ward));
        await LoadAsync();
    }

    /// <summary>
    /// "Delete" here is DELETE /wards/{ward}, which the backend implements as an is_active
    /// soft-deactivate (never a hard row delete) — the ward drops out of this list but its
    /// admission history stays intact. Matches the Users module's activate/deactivate idiom.
    /// </summary>
    [RelayCommand]
    private async Task DeactivateAsync(WardDto ward)
    {
        var confirmed = System.Windows.MessageBox.Show(
            $"Désactiver le service « {ward.Name} » ? Il ne sera plus proposé pour de nouvelles admissions, mais l'historique est conservé.",
            "Confirmer la désactivation",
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
            await _wardsApi.DeactivateAsync(ward.Id);
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ApplyServerError(ex);
            IsBusy = false;
        }
    }
}
