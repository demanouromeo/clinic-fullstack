using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CliniquesSainteSylvie.Desktop.Models;
using CliniquesSainteSylvie.Desktop.Services.Api;
using CliniquesSainteSylvie.Desktop.ViewModels.Common;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Admissions;

public sealed partial class AdmissionFormViewModel(AdmissionsApi admissionsApi, BedsApi bedsApi, StaffApi staffApi) : DialogViewModelBase
{
    [ObservableProperty]
    private ObservableCollection<BedDto> _availableBeds = [];

    [ObservableProperty]
    private ObservableCollection<StaffDto> _doctors = [];

    [ObservableProperty]
    private int? _patientId;

    [ObservableProperty]
    private int? _bedId;

    [ObservableProperty]
    private int? _admittingDoctorId;

    [ObservableProperty]
    private string? _reason;

    [ObservableProperty]
    private string? _diagnosis;

    public void Initialize()
    {
        PatientId = null;
        BedId = null;
        AdmittingDoctorId = null;
        Reason = null;
        Diagnosis = null;
        _ = LoadOptionsAsync();
    }

    private async Task LoadOptionsAsync()
    {
        try
        {
            var beds = await bedsApi.GetAllAsync(status: "available");
            AvailableBeds = new ObservableCollection<BedDto>(beds);

            var doctors = await staffApi.GetAsync("doctor");
            Doctors = new ObservableCollection<StaffDto>(doctors);
        }
        catch (Exception ex)
        {
            ApplyServerError(ex);
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (PatientId is null)
        {
            ErrorMessage = "Veuillez sélectionner un patient.";
            return;
        }

        if (BedId is null)
        {
            ErrorMessage = "Veuillez sélectionner un lit.";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            var payload = new
            {
                patient_id = PatientId,
                bed_id = BedId,
                admitting_doctor_id = AdmittingDoctorId,
                reason = string.IsNullOrWhiteSpace(Reason) ? null : Reason,
                diagnosis = string.IsNullOrWhiteSpace(Diagnosis) ? null : Diagnosis,
            };

            await admissionsApi.CreateAsync(payload);
            RequestClose(true);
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
    private void Cancel() => RequestClose(false);
}
