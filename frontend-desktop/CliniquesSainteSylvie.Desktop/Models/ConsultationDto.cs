namespace CliniquesSainteSylvie.Desktop.Models;

public sealed record ConsultationDto(
    int Id,
    PatientDto? Patient,
    int PatientId,
    UserDto? Doctor,
    int? DoctorId,
    int? AppointmentId,
    DateTimeOffset VisitDate,
    string? ChiefComplaint,
    decimal? TemperatureC,
    string? BloodPressure,
    int? PulseBpm,
    decimal? WeightKg,
    decimal? HeightCm,
    string? Notes,
    string? Diagnosis,
    string? Prescription,
    string Status,
    DateTimeOffset CreatedAt);
