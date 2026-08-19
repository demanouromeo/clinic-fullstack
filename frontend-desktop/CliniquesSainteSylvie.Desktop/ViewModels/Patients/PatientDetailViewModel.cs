using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CliniquesSainteSylvie.Desktop.Models;
using CliniquesSainteSylvie.Desktop.Services.Api;
using CliniquesSainteSylvie.Desktop.ViewModels.Common;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Patients;

/// <summary>Read-only viewer mirroring PatientDetailPage.jsx: patient info plus related appointments/consultations/invoices.</summary>
public sealed partial class PatientDetailViewModel(AppointmentsApi appointmentsApi, ConsultationsApi consultationsApi, InvoicesApi invoicesApi)
    : DialogViewModelBase
{
    [ObservableProperty]
    private PatientDto? _patient;

    [ObservableProperty]
    private ObservableCollection<AppointmentDto> _appointments = [];

    [ObservableProperty]
    private ObservableCollection<ConsultationDto> _consultations = [];

    [ObservableProperty]
    private ObservableCollection<InvoiceDto> _invoices = [];

    public void Initialize(PatientDto patient)
    {
        Patient = patient;
        _ = LoadRelatedAsync(patient.Id);
    }

    private async Task LoadRelatedAsync(int patientId)
    {
        IsBusy = true;
        ErrorMessage = null;

        try
        {
            var appointments = await appointmentsApi.GetForPatientAsync(patientId);
            Appointments = new ObservableCollection<AppointmentDto>(appointments.Data);

            var consultations = await consultationsApi.GetForPatientAsync(patientId);
            Consultations = new ObservableCollection<ConsultationDto>(consultations.Data);

            var invoices = await invoicesApi.GetForPatientAsync(patientId);
            Invoices = new ObservableCollection<InvoiceDto>(invoices.Data);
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
