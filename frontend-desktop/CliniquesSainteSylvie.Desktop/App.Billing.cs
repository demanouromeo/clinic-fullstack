using Microsoft.Extensions.DependencyInjection;
using CliniquesSainteSylvie.Desktop.Services.Dialogs;
using CliniquesSainteSylvie.Desktop.ViewModels.Billing;
using CliniquesSainteSylvie.Desktop.Views.Billing;

namespace CliniquesSainteSylvie.Desktop;

public partial class App
{
    private static partial void RegisterBillingModule(IServiceCollection services)
    {
        services.AddTransient<InvoicesViewModel>();
        services.AddTransient<InvoiceFormViewModel>();
        services.AddTransient<InvoiceDetailViewModel>();
        services.AddTransient<InvoiceFormWindow>();
        services.AddTransient<InvoiceDetailWindow>();
    }

    private static partial void RegisterBillingDialogs(DialogService dialogService)
    {
        dialogService.Register<InvoiceFormViewModel, InvoiceFormWindow>();
        dialogService.Register<InvoiceDetailViewModel, InvoiceDetailWindow>();
    }
}
