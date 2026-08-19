using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CliniquesSainteSylvie.Desktop.Common;
using CliniquesSainteSylvie.Desktop.Models;
using CliniquesSainteSylvie.Desktop.Services.Api;
using CliniquesSainteSylvie.Desktop.Services.Auth;
using CliniquesSainteSylvie.Desktop.ViewModels.Common;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Admissions;

/// <summary>
/// Read-only admission info plus two append-only mutations: add a progress note (any time) and
/// discharge (only while status == active). There is no edit/cancel/delete path — matches the
/// backend's AdmissionController, which never exposes one, and the never-hard-delete-clinical-
/// records convention (CLAUDE.md).
/// </summary>
public sealed partial class AdmissionDetailViewModel(AdmissionsApi admissionsApi, ISessionService session) : DialogViewModelBase
{
    private int _admissionId;

    [ObservableProperty]
    private AdmissionDto? _admission;

    [ObservableProperty]
    private string _note = string.Empty;

    [ObservableProperty]
    private string _dischargeSummary = string.Empty;

    public bool CanManage => session.Can(Permissions.AdmissionsManage);

    public void Initialize(int admissionId) => _ = LoadAsync(admissionId);

    private async Task LoadAsync(int admissionId)
    {
        _admissionId = admissionId;
        IsBusy = true;
        ErrorMessage = null;

        try
        {
            Admission = await admissionsApi.GetAsync(admissionId);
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
    private async Task AddNoteAsync()
    {
        if (string.IsNullOrWhiteSpace(Note))
        {
            ErrorMessage = "Veuillez saisir une note.";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            Admission = await admissionsApi.AddNoteAsync(_admissionId, new { note = Note.Trim() });
            Note = string.Empty;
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
    private async Task DischargeAsync()
    {
        if (string.IsNullOrWhiteSpace(DischargeSummary))
        {
            ErrorMessage = "Veuillez saisir un résumé de sortie.";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            Admission = await admissionsApi.DischargeAsync(_admissionId, new { discharge_summary = DischargeSummary.Trim() });
            DischargeSummary = string.Empty;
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
    private void Close() => RequestClose();
}
