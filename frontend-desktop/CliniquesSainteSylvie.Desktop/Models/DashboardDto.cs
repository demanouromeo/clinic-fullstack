namespace CliniquesSainteSylvie.Desktop.Models;

public sealed record NextAppointmentDto(
    int Id,
    string PatientName,
    string DoctorName,
    DateTimeOffset ScheduledAt,
    string Status);

public sealed record DashboardDto(
    int PatientsTotal,
    int AppointmentsToday,
    int AppointmentsUpcoming,
    int RevenueToday,
    int InvoicesUnpaid,
    int BedsTotal,
    int BedsOccupied,
    int AdmissionsActive,
    int DeliveriesThisMonth,
    int LabOrdersPending,
    int ImagingOrdersPending,
    int MedicationsLowStock,
    List<NextAppointmentDto> NextAppointments,
    DashboardChartsDto Charts);
