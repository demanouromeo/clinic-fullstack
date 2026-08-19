using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CliniquesSainteSylvie.Desktop.Common;
using CliniquesSainteSylvie.Desktop.Models;
using CliniquesSainteSylvie.Desktop.Services.Api;
using CliniquesSainteSylvie.Desktop.Services.Auth;
using CliniquesSainteSylvie.Desktop.ViewModels.Common;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Wards;

/// <summary>
/// Mirrors WardsPage.jsx's BedsModal: shows a ward's beds with a per-row status dropdown that
/// saves immediately on change (no separate "Save" button per row), plus a small add-bed form.
/// Beds have no delete endpoint — only status transitions (BedController never exposes one).
/// </summary>
public sealed partial class BedsManagementViewModel(BedsApi bedsApi, WardsApi wardsApi, ISessionService session) : DialogViewModelBase
{
    private int _wardId;

    [ObservableProperty]
    private string _wardName = string.Empty;

    [ObservableProperty]
    private ObservableCollection<BedRowViewModel> _beds = [];

    [ObservableProperty]
    private string _newBedCode = string.Empty;

    public bool CanManage => session.Can(Permissions.WardsManage);

    public void Initialize(WardDto ward)
    {
        _wardId = ward.Id;
        WardName = ward.Name;
        Beds = new ObservableCollection<BedRowViewModel>((ward.Beds ?? []).Select(MakeRow));
    }

    private BedRowViewModel MakeRow(BedDto bed) => new(bed, bedsApi, this);

    /// <summary>Public wrapper so BedRowViewModel (not a ViewModelBase) can surface a failed
    /// per-row status update onto this dialog's ErrorMessage.</summary>
    public void ReportRowError(Exception ex) => ApplyServerError(ex);

    [RelayCommand]
    private async Task AddBedAsync()
    {
        if (string.IsNullOrWhiteSpace(NewBedCode))
        {
            ErrorMessage = "Veuillez indiquer un code de lit.";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            await bedsApi.CreateAsync(new { ward_id = _wardId, code = NewBedCode.Trim() });
            NewBedCode = string.Empty;
            await ReloadAsync();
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

    private async Task ReloadAsync()
    {
        try
        {
            var ward = await wardsApi.GetAsync(_wardId);
            Beds = new ObservableCollection<BedRowViewModel>((ward.Beds ?? []).Select(MakeRow));
        }
        catch (Exception ex)
        {
            ApplyServerError(ex);
        }
    }

    [RelayCommand]
    private void Close() => RequestClose();
}

/// <summary>
/// Wraps one bed row so its status ComboBox can save on change without a per-row Save button.
/// Deliberately a plain ObservableObject (not ViewModelBase) — it makes its own scoped API call
/// rather than sharing IsBusy/ErrorMessage with the whole dialog.
/// </summary>
public sealed partial class BedRowViewModel : ObservableObject
{
    private readonly BedsApi _bedsApi;
    private readonly BedsManagementViewModel _parent;

    public int Id { get; }
    public string Code { get; }

    [ObservableProperty]
    private string _status;

    public BedRowViewModel(BedDto bed, BedsApi bedsApi, BedsManagementViewModel parent)
    {
        Id = bed.Id;
        Code = bed.Code;
        _status = bed.Status;
        _bedsApi = bedsApi;
        _parent = parent;
    }

    partial void OnStatusChanged(string? oldValue, string newValue) => _ = UpdateAsync(oldValue, newValue);

    private async Task UpdateAsync(string? previousStatus, string status)
    {
        try
        {
            await _bedsApi.UpdateAsync(Id, new { status });
        }
        catch (Exception ex)
        {
            // Revert the dropdown to the last known-good value — e.g. the backend rejects
            // taking an occupied bed out of service, and leaving the UI on the rejected value
            // would silently disagree with what the server actually persisted.
            Status = previousStatus ?? Status;
            _parent.ReportRowError(ex);
        }
    }
}
