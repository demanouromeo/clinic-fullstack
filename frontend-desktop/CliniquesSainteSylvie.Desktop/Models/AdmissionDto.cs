namespace CliniquesSainteSylvie.Desktop.Models;

public sealed record AdmissionDto(
    int Id,
    PatientDto? Patient,
    int PatientId,
    BedDto? Bed,
    int BedId,
    UserDto? AdmittingDoctor,
    int? AdmittingDoctorId,
    string? Reason,
    string? Diagnosis,
    string Status,
    DateTimeOffset AdmittedAt,
    DateTimeOffset? DischargedAt,
    string? DischargeSummary,
    List<AdmissionNoteDto>? Notes,
    DateTimeOffset CreatedAt);

public sealed record AdmissionNoteDto(
    int Id,
    int AdmissionId,
    UserDto? Author,
    string Note,
    DateTimeOffset CreatedAt);
