using Microsoft.Extensions.DependencyInjection;
using CliniquesSainteSylvie.Desktop.Services.Dialogs;
using CliniquesSainteSylvie.Desktop.ViewModels.Patients;
using CliniquesSainteSylvie.Desktop.Views.Patients;

namespace CliniquesSainteSylvie.Desktop;

public partial class App
{
    private static partial void RegisterPatientsModule(IServiceCollection services)
    {
        services.AddTransient<PatientsViewModel>();
        services.AddTransient<PatientFormViewModel>();
        services.AddTransient<PatientDetailViewModel>();
        services.AddTransient<PatientFormWindow>();
        services.AddTransient<PatientDetailWindow>();
    }

    private static partial void RegisterPatientsDialogs(DialogService dialogService)
    {
        dialogService.Register<PatientFormViewModel, PatientFormWindow>();
        dialogService.Register<PatientDetailViewModel, PatientDetailWindow>();
    }
}
