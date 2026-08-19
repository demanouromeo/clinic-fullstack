namespace CliniquesSainteSylvie.Desktop.Models;

public sealed record MonthlyCountDto(string Month, int Count);

public sealed record MonthlyAppointmentsDto(string Month, int Completed, int Cancelled, int NoShow, int Scheduled);

public sealed record MonthlyRevenueDto(string Month, int Amount);

public sealed record WardBedsDto(string Ward, int Available, int Occupied);

public sealed record MonthlyAdmissionsDeliveriesDto(string Month, int Admissions, int Deliveries);

public sealed record MonthlyLabImagingDto(string Month, int LabOrders, int ImagingOrders);

public sealed record MedicationStockDto(string Name, int StockQuantity, int LowStockThreshold);

public sealed record DashboardChartsDto(
    List<MonthlyCountDto> PatientsMonthly,
    List<MonthlyAppointmentsDto> AppointmentsMonthly,
    List<MonthlyRevenueDto> RevenueMonthly,
    List<WardBedsDto> BedsByWard,
    List<MonthlyAdmissionsDeliveriesDto> AdmissionsDeliveriesMonthly,
    List<MonthlyLabImagingDto> LabImagingMonthly,
    List<MedicationStockDto> MedicationsStock);
