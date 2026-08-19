namespace CliniquesSainteSylvie.Desktop.Models;

public sealed record PatientDto(
    int Id,
    string PatientNumber,
    string FirstName,
    string LastName,
    string FullName,
    DateOnly? DateOfBirth,
    string? Sex,
    string? Phone,
    string? Email,
    string? Address,
    string? CsuNumber,
    string? CnpsNumber,
    string? EmergencyContactName,
    string? EmergencyContactPhone,
    string? Allergies,
    string? MedicalHistory,
    string? AvatarUrl,
    DateTimeOffset CreatedAt);
