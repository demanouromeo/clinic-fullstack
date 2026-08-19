using System.Collections.ObjectModel;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CliniquesSainteSylvie.Desktop.Models;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Common;

/// <summary>
/// Shared shape for every paginated, searchable list page (Patients/Appointments/Consultations/
/// Invoices/Users) — mirrors the repeated useQuery(['x', search]) + Laravel paginator pattern
/// used by every equivalent React list page. SearchText changes are debounced 400ms (there is
/// no server round-trip on every keystroke, unlike the web app's per-render fetch) and always
/// reset back to page 1, matching how a fresh search implicitly does on the web.
/// </summary>
public abstract partial class PagedListViewModelBase<TItem> : ViewModelBase
{
    private readonly DispatcherTimer _searchDebounce;

    [ObservableProperty]
    private ObservableCollection<TItem> _items = [];

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private int _currentPage = 1;

    [ObservableProperty]
    private int _lastPage = 1;

    [ObservableProperty]
    private int _total;

    protected PagedListViewModelBase()
    {
        _searchDebounce = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(400) };
        _searchDebounce.Tick += async (_, _) =>
        {
            _searchDebounce.Stop();
            CurrentPage = 1;
            await LoadAsync();
        };
    }

    partial void OnSearchTextChanged(string value)
    {
        _searchDebounce.Stop();
        _searchDebounce.Start();
    }

    partial void OnCurrentPageChanged(int value)
    {
        PreviousPageCommand.NotifyCanExecuteChanged();
        NextPageCommand.NotifyCanExecuteChanged();
    }

    partial void OnLastPageChanged(int value) => NextPageCommand.NotifyCanExecuteChanged();

    protected abstract Task<PagedResult<TItem>> FetchPageAsync(int page, string search, CancellationToken ct);

    [RelayCommand]
    public async Task LoadAsync()
    {
        IsBusy = true;
        ErrorMessage = null;

        try
        {
            var result = await FetchPageAsync(CurrentPage, SearchText, CancellationToken.None);
            Items = new ObservableCollection<TItem>(result.Data);
            CurrentPage = result.Meta.CurrentPage;
            LastPage = result.Meta.LastPage;
            Total = result.Meta.Total;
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

    [RelayCommand(CanExecute = nameof(CanGoPrevious))]
    private Task PreviousPageAsync()
    {
        CurrentPage--;
        return LoadAsync();
    }

    private bool CanGoPrevious() => CurrentPage > 1 && !IsBusy;

    [RelayCommand(CanExecute = nameof(CanGoNext))]
    private Task NextPageAsync()
    {
        CurrentPage++;
        return LoadAsync();
    }

    private bool CanGoNext() => CurrentPage < LastPage && !IsBusy;
}
