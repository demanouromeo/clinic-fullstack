using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CliniquesSainteSylvie.Desktop.Models;
using CliniquesSainteSylvie.Desktop.Services.Api;
using CliniquesSainteSylvie.Desktop.ViewModels.Common;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Consultations;

public sealed partial class ConsultationFormViewModel(ConsultationsApi consultationsApi, StaffApi staffApi) : DialogViewModelBase
{
    [ObservableProperty]
    private ObservableCollection<StaffDto> _doctors = [];

    [ObservableProperty]
    private int? _patientId;

    [ObservableProperty]
    private int? _doctorId;

    [ObservableProperty]
    private DateTime? _visitDate;

    [ObservableProperty]
    private string _visitTime = "09:00";

    [ObservableProperty]
    private string? _chiefComplaint;

    [ObservableProperty]
    private string? _temperatureC;

    [ObservableProperty]
    private string? _bloodPressure;

    [ObservableProperty]
    private string? _pulseBpm;

    [ObservableProperty]
    private string? _weightKg;

    [ObservableProperty]
    private string? _diagnosis;

    [ObservableProperty]
    private string? _prescription;

    [ObservableProperty]
    private string? _notes;

    public void Initialize()
    {
        PatientId = null;
        DoctorId = null;
        VisitDate = DateTime.Today;
        VisitTime = "09:00";
        ChiefComplaint = null;
        TemperatureC = null;
        BloodPressure = null;
        PulseBpm = null;
        WeightKg = null;
        Diagnosis = null;
        Prescription = null;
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

        if (VisitDate is null || !TimeOnly.TryParse(VisitTime, out var time))
        {
            ErrorMessage = "Veuillez indiquer une date et une heure valides.";
            return;
        }

        var visitDateTime = VisitDate.Value.Date.Add(time.ToTimeSpan());

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            var payload = new
            {
                patient_id = PatientId,
                doctor_id = DoctorId,
                visit_date = visitDateTime,
                chief_complaint = string.IsNullOrWhiteSpace(ChiefComplaint) ? null : ChiefComplaint,
                temperature_c = ParseDecimal(TemperatureC),
                blood_pressure = string.IsNullOrWhiteSpace(BloodPressure) ? null : BloodPressure,
                pulse_bpm = ParseInt(PulseBpm),
                weight_kg = ParseDecimal(WeightKg),
                diagnosis = string.IsNullOrWhiteSpace(Diagnosis) ? null : Diagnosis,
                prescription = string.IsNullOrWhiteSpace(Prescription) ? null : Prescription,
                notes = string.IsNullOrWhiteSpace(Notes) ? null : Notes,
            };

            await consultationsApi.CreateAsync(payload);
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

    private static decimal? ParseDecimal(string? value) =>
        decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var result) ? result : null;

    private static int? ParseInt(string? value) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) ? result : null;

    [RelayCommand]
    private void Cancel() => RequestClose(false);
}
