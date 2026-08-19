using Microsoft.Extensions.DependencyInjection;
using CliniquesSainteSylvie.Desktop.Services.Dialogs;
using CliniquesSainteSylvie.Desktop.ViewModels.Appointments;
using CliniquesSainteSylvie.Desktop.Views.Appointments;

namespace CliniquesSainteSylvie.Desktop;

public partial class App
{
    private static partial void RegisterAppointmentsModule(IServiceCollection services)
    {
        services.AddTransient<AppointmentsViewModel>();
        services.AddTransient<AppointmentFormViewModel>();
        services.AddTransient<AppointmentFormWindow>();
    }

    private static partial void RegisterAppointmentsDialogs(DialogService dialogService)
    {
        dialogService.Register<AppointmentFormViewModel, AppointmentFormWindow>();
    }
}
