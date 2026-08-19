namespace CliniquesSainteSylvie.Desktop.Common;

/// <summary>
/// Mirrors the permission strings seeded by backend/database/seeders/RolesAndPermissionsSeeder.php.
/// Centralized here (the React app inlines these as scattered literals in Layout.jsx/App.jsx instead).
/// </summary>
public static class Permissions
{
    public const string PatientsView = "patients.view";
    public const string PatientsManage = "patients.manage";
    public const string AppointmentsView = "appointments.view";
    public const string AppointmentsManage = "appointments.manage";
    public const string ConsultationsView = "consultations.view";
    public const string ConsultationsManage = "consultations.manage";
    public const string ServicesManage = "services.manage";
    public const string WardsManage = "wards.manage";
    public const string AdmissionsView = "admissions.view";
    public const string AdmissionsManage = "admissions.manage";
    public const string InvoicesView = "invoices.view";
    public const string InvoicesManage = "invoices.manage";
    public const string PaymentsManage = "payments.manage";
    public const string UsersManage = "users.manage";
    public const string ReportsView = "reports.view";
}
