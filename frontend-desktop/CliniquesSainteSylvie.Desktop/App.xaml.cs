using System.Globalization;
using System.Threading;
using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using CliniquesSainteSylvie.Desktop.Services.Api;
using CliniquesSainteSylvie.Desktop.Services.Auth;
using CliniquesSainteSylvie.Desktop.Services.Dialogs;
using CliniquesSainteSylvie.Desktop.Services.Navigation;
using CliniquesSainteSylvie.Desktop.ViewModels;
using CliniquesSainteSylvie.Desktop.ViewModels.Auth;
using CliniquesSainteSylvie.Desktop.ViewModels.Dashboard;
using CliniquesSainteSylvie.Desktop.ViewModels.Shell;
using CliniquesSainteSylvie.Desktop.Views;

namespace CliniquesSainteSylvie.Desktop;

public partial class App : Application
{
    private IHost? _host;

    /// <summary>
    /// Resolves lightweight leaf dependencies (currently PatientsApi, for PatientPickerControl's
    /// autocomplete) for controls instantiated directly by the XAML parser rather than by DI —
    /// UserControls have no constructor injection path, so this is the pragmatic escape hatch
    /// instead of threading IServiceProvider through every parent ViewModel that hosts a picker.
    /// </summary>
    public static IServiceProvider Services { get; private set; } = null!;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // App defaults to fr-FR regardless of the Windows OS locale — matches CLAUDE.md's
        // "French default" bilingual requirement (an EN toggle is a later addition, not v1
        // scope). Every FrameworkElement's language then follows via FrameworkElement.LanguageProperty
        // so WPF's own culture-aware bindings (e.g. date formatting in XAML) pick it up too.
        var frenchCulture = CultureInfo.GetCultureInfo("fr-FR");
        Thread.CurrentThread.CurrentCulture = frenchCulture;
        Thread.CurrentThread.CurrentUICulture = frenchCulture;
        CultureInfo.DefaultThreadCurrentCulture = frenchCulture;
        CultureInfo.DefaultThreadCurrentUICulture = frenchCulture;
        FrameworkElement.LanguageProperty.OverrideMetadata(
            typeof(FrameworkElement),
            new FrameworkPropertyMetadata(System.Windows.Markup.XmlLanguage.GetLanguage(frenchCulture.IetfLanguageTag)));

        // "Production" build/deploy sets CLINIQUESS_ENVIRONMENT=Production to layer
        // appsettings.Production.json's API base URL over the default (local dev) one — a
        // config-only swap, no code change, per the plan's "configurable for production later".
        var environment = Environment.GetEnvironmentVariable("CLINIQUESS_ENVIRONMENT") ?? "Development";

        _host = Host.CreateDefaultBuilder()
            .ConfigureAppConfiguration(config =>
            {
                config.SetBasePath(AppContext.BaseDirectory);
                config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: false);
                config.AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: false);
            })
            .ConfigureServices((context, services) =>
            {
                services.Configure<ApiOptions>(context.Configuration.GetSection("Api"));

                services.AddSingleton<ITokenStore, DpapiTokenStore>();
                services.AddSingleton<ISessionService, SessionService>();
                services.AddSingleton<INavigationService, NavigationService>();

                services.AddTransient<AuthorizationHandler>();
                services.AddHttpClient("api", (sp, client) =>
                {
                    var options = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<ApiOptions>>().Value;
                    client.BaseAddress = new Uri(options.BaseUrl);
                }).AddHttpMessageHandler<AuthorizationHandler>();

                services.AddSingleton<ApiClient>();
                services.AddSingleton<AuthApi>();
                services.AddSingleton<DashboardApi>();
                services.AddSingleton<PatientsApi>();
                services.AddSingleton<AppointmentsApi>();
                services.AddSingleton<ConsultationsApi>();
                services.AddSingleton<ServicesApi>();
                services.AddSingleton<WardsApi>();
                services.AddSingleton<BedsApi>();
                services.AddSingleton<AdmissionsApi>();
                services.AddSingleton<InvoicesApi>();
                services.AddSingleton<UsersApi>();
                services.AddSingleton<StaffApi>();
                services.AddSingleton<RolesApi>();

                services.AddSingleton<DialogService>();
                services.AddSingleton<IDialogService>(sp => sp.GetRequiredService<DialogService>());

                services.AddSingleton<MainWindowViewModel>();
                services.AddTransient<LoginViewModel>();
                services.AddTransient<ShellViewModel>();
                services.AddTransient<DashboardViewModel>();

                RegisterPatientsModule(services);
                RegisterAppointmentsModule(services);
                RegisterConsultationsModule(services);
                RegisterServicesModule(services);
                RegisterWardsModule(services);
                RegisterAdmissionsModule(services);
                RegisterBillingModule(services);
                RegisterUsersModule(services);
                RegisterProfileModule(services);

                services.AddSingleton<MainWindow>();
            })
            .Build();

        Services = _host.Services;

        var dialogService = _host.Services.GetRequiredService<DialogService>();
        RegisterPatientsDialogs(dialogService);
        RegisterAppointmentsDialogs(dialogService);
        RegisterConsultationsDialogs(dialogService);
        RegisterServicesDialogs(dialogService);
        RegisterWardsDialogs(dialogService);
        RegisterAdmissionsDialogs(dialogService);
        RegisterBillingDialogs(dialogService);
        RegisterUsersDialogs(dialogService);
        RegisterProfileDialogs(dialogService);

        await _host.StartAsync();

        var session = _host.Services.GetRequiredService<ISessionService>();
        var authApi = _host.Services.GetRequiredService<AuthApi>();
        var mainWindowViewModel = _host.Services.GetRequiredService<MainWindowViewModel>();
        var mainWindow = _host.Services.GetRequiredService<MainWindow>();

        mainWindow.Show();

        // Silent auto-login: a persisted token from a previous "stay signed in" session is
        // validated against GET /me before trusting it — a stale/revoked token falls through
        // to LoginView exactly like a fresh install would.
        if (await session.TryRestoreAsync())
        {
            try
            {
                var user = await authApi.MeAsync();
                session.UpdateUser(user);
                mainWindowViewModel.ShowShell();
            }
            catch
            {
                await session.ClearAsync();
                mainWindowViewModel.ShowLogin();
            }
        }
        else
        {
            mainWindowViewModel.ShowLogin();
        }
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        if (_host is not null)
        {
            await _host.StopAsync();
            _host.Dispose();
        }

        base.OnExit(e);
    }

    private static partial void RegisterPatientsModule(IServiceCollection services);
    private static partial void RegisterAppointmentsModule(IServiceCollection services);
    private static partial void RegisterConsultationsModule(IServiceCollection services);
    private static partial void RegisterServicesModule(IServiceCollection services);
    private static partial void RegisterWardsModule(IServiceCollection services);
    private static partial void RegisterAdmissionsModule(IServiceCollection services);
    private static partial void RegisterBillingModule(IServiceCollection services);
    private static partial void RegisterUsersModule(IServiceCollection services);
    private static partial void RegisterProfileModule(IServiceCollection services);

    private static partial void RegisterPatientsDialogs(DialogService dialogService);
    private static partial void RegisterAppointmentsDialogs(DialogService dialogService);
    private static partial void RegisterConsultationsDialogs(DialogService dialogService);
    private static partial void RegisterServicesDialogs(DialogService dialogService);
    private static partial void RegisterWardsDialogs(DialogService dialogService);
    private static partial void RegisterAdmissionsDialogs(DialogService dialogService);
    private static partial void RegisterBillingDialogs(DialogService dialogService);
    private static partial void RegisterUsersDialogs(DialogService dialogService);
    private static partial void RegisterProfileDialogs(DialogService dialogService);
}
