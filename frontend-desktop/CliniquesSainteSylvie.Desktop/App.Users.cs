using Microsoft.Extensions.DependencyInjection;
using CliniquesSainteSylvie.Desktop.Services.Dialogs;
using CliniquesSainteSylvie.Desktop.ViewModels.Users;
using CliniquesSainteSylvie.Desktop.Views.Users;

namespace CliniquesSainteSylvie.Desktop;

public partial class App
{
    private static partial void RegisterUsersModule(IServiceCollection services)
    {
        services.AddTransient<UsersViewModel>();
        services.AddTransient<UserFormViewModel>();
        services.AddTransient<UserFormWindow>();
    }

    private static partial void RegisterUsersDialogs(DialogService dialogService)
    {
        dialogService.Register<UserFormViewModel, UserFormWindow>();
    }
}
