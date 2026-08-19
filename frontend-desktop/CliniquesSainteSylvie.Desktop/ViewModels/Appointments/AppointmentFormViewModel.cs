using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CliniquesSainteSylvie.Desktop.Models;
using CliniquesSainteSylvie.Desktop.Services.Api;
using CliniquesSainteSylvie.Desktop.ViewModels.Common;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Appointments;

public sealed partial class AppointmentFormViewModel(AppointmentsApi appointmentsApi, StaffApi staffApi) : DialogViewModelBase
{
    [ObservableProperty]
    private ObservableCollection<StaffDto> _doctors = [];

    [ObservableProperty]
    private int? _patientId;

    [ObservableProperty]
    private int? _doctorId;

    [ObservableProperty]
    private DateTime? _scheduledDate;

    [ObservableProperty]
    private string _scheduledTime = "09:00";

    [ObservableProperty]
    private string? _reason;

    [ObservableProperty]
    private string? _notes;

    public void Initialize()
    {
        PatientId = null;
        DoctorId = null;
        ScheduledDate = DateTime.Today;
        ScheduledTime = "09:00";
        Reason = null;
        Notes = null;
        _ = LoadDoctorsAsync();
    }

    private async Task LoadDoctorsAsync()
    {
        try
        {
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

        if (DoctorId is null)
        {
            ErrorMessage = "Veuillez sélectionner un médecin.";
            return;
        }

        if (ScheduledDate is null || !TimeOnly.TryParse(ScheduledTime, out var time))
        {
            ErrorMessage = "Veuillez indiquer une date et une heure valides.";
            return;
        }

        var scheduledAt = ScheduledDate.Value.Date.Add(time.ToTimeSpan());

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            var payload = new
            {
                patient_id = PatientId,
                doctor_id = DoctorId,
                scheduled_at = scheduledAt,
                reason = string.IsNullOrWhiteSpace(Reason) ? null : Reason,
                notes = string.IsNullOrWhiteSpace(Notes) ? null : Notes,
            };

            await appointmentsApi.CreateAsync(payload);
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
