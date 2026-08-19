using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CliniquesSainteSylvie.Desktop.Models;
using CliniquesSainteSylvie.Desktop.Services.Api;
using CliniquesSainteSylvie.Desktop.ViewModels.Common;

namespace CliniquesSainteSylvie.Desktop.ViewModels.Patients;

public sealed partial class PatientFormViewModel(PatientsApi patientsApi) : DialogViewModelBase
{
    private int? _patientId;

    [ObservableProperty]
    private string _title = "Nouveau patient";

    [ObservableProperty]
    private string _firstName = string.Empty;

    [ObservableProperty]
    private string _lastName = string.Empty;

    [ObservableProperty]
    private string? _sex;

    [ObservableProperty]
    private DateTime? _dateOfBirth;

    [ObservableProperty]
    private string? _phone;

    [ObservableProperty]
    private string? _email;

    [ObservableProperty]
    private string? _address;

    [ObservableProperty]
    private string? _csuNumber;

    [ObservableProperty]
    private string? _cnpsNumber;

    [ObservableProperty]
    private string? _emergencyContactName;

    [ObservableProperty]
    private string? _emergencyContactPhone;

    [ObservableProperty]
    private string? _allergies;

    [ObservableProperty]
    private string? _medicalHistory;

    public void InitializeForCreate()
    {
        _patientId = null;
        Title = "Nouveau patient";
    }

    public void InitializeForEdit(PatientDto patient)
    {
        _patientId = patient.Id;
        Title = patient.FullName;
        FirstName = patient.FirstName;
        LastName = patient.LastName;
        Sex = patient.Sex;
        DateOfBirth = patient.DateOfBirth?.ToDateTime(TimeOnly.MinValue);
        Phone = patient.Phone;
        Email = patient.Email;
        Address = patient.Address;
        CsuNumber = patient.CsuNumber;
        CnpsNumber = patient.CnpsNumber;
        EmergencyContactName = patient.EmergencyContactName;
        EmergencyContactPhone = patient.EmergencyContactPhone;
        Allergies = patient.Allergies;
        MedicalHistory = patient.MedicalHistory;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName))
        {
            ErrorMessage = "Le prénom et le nom sont obligatoires.";
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            var payload = new
            {
                first_name = FirstName.Trim(),
                last_name = LastName.Trim(),
                sex = string.IsNullOrWhiteSpace(Sex) ? null : Sex,
                date_of_birth = DateOfBirth.HasValue ? DateOnly.FromDateTime(DateOfBirth.Value) : (DateOnly?)null,
                phone = string.IsNullOrWhiteSpace(Phone) ? null : Phone,
                email = string.IsNullOrWhiteSpace(Email) ? null : Email,
                address = string.IsNullOrWhiteSpace(Address) ? null : Address,
                csu_number = string.IsNullOrWhiteSpace(CsuNumber) ? null : CsuNumber,
                cnps_number = string.IsNullOrWhiteSpace(CnpsNumber) ? null : CnpsNumber,
                emergency_contact_name = string.IsNullOrWhiteSpace(EmergencyContactName) ? null : EmergencyContactName,
                emergency_contact_phone = string.IsNullOrWhiteSpace(EmergencyContactPhone) ? null : EmergencyContactPhone,
                allergies = string.IsNullOrWhiteSpace(Allergies) ? null : Allergies,
                medical_history = string.IsNullOrWhiteSpace(MedicalHistory) ? null : MedicalHistory,
            };

            if (_patientId is int id)
            {
                await patientsApi.UpdateAsync(id, payload);
            }
            else
            {
                await patientsApi.CreateAsync(payload);
            }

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
