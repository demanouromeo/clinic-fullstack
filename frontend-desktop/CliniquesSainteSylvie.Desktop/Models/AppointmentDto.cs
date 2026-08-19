namespace CliniquesSainteSylvie.Desktop.Models;

public sealed record AppointmentDto(
    int Id,
    PatientDto? Patient,
    int PatientId,
    UserDto? Doctor,
    int? DoctorId,
    DateTimeOffset ScheduledAt,
    string? Reason,
    string Status,
    string? Notes,
    DateTimeOffset CreatedAt);
