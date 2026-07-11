using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using RestaurantPOS.Application.Interfaces.Services;
using RestaurantPOS.Persistence;
using RestaurantPOS.UI.Services;
using RestaurantPOS.UI.ViewModels;
using RestaurantPOS.UI.Views.Shell;
using Serilog;
using System.IO;
using System.Windows;
using RestaurantPOS.Shared.Constants;

namespace RestaurantPOS.UI;

/// <summary>
/// Application entry point and DI composition root.
/// 
/// WHY IHost instead of just ServiceCollection?
/// IHost gives us:
///   - IConfiguration (appsettings.json, env vars)
///   - ILogger integration with Serilog
///   - Graceful startup and shutdown lifecycle
///   - Background service support (for future order queue, auto-backup)
/// 
/// The Host is started before the WPF Application.Run() loop,
/// and stopped on Exit — clean resource management.
/// </summary>
public partial class App : System.Windows.Application
{
    private IHost _host = null!;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // ── Configure Serilog before host builds ───────────────────────────
        // This ensures even host startup errors are logged to file
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.File(
                path: Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs", "restaurantpos-.log"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 30,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            .CreateLogger();

        try
        {
            Log.Information("=== {AppName} v{Version} Starting ===",
                AppConstants.AppName, AppConstants.AppVersion);

            _host = CreateHostBuilder().Build();

            // Initialize the DI-aware ServiceLocator for code that cannot
            // receive services through constructor injection (e.g., XAML-created controls)
            ServiceLocator.Initialize(_host.Services);

            await _host.StartAsync();

            // Run database migrations/seeding
            using (var scope = _host.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<RestaurantPOS.Persistence.Context.RestaurantDbContext>();
                await RestaurantPOS.Persistence.Seeds.DbSeeder.SeedAsync(dbContext);
            }

            // Launch the main shell window
            var mainWindow = _host.Services.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Application failed to start.");
            MessageBox.Show(
                $"Failed to start {AppConstants.AppName}:\n\n{ex.Message}",
                "Startup Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown(1);
        }
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        Log.Information("Application shutting down.");
        await _host.StopAsync(TimeSpan.FromSeconds(5));
        _host.Dispose();
        Log.CloseAndFlush();
        base.OnExit(e);
    }

    private static IHostBuilder CreateHostBuilder() =>
        Host.CreateDefaultBuilder()
            .UseSerilog()
            .UseDefaultServiceProvider(options =>
            {
                options.ValidateScopes = false;
                options.ValidateOnBuild = false;
            })
            .ConfigureAppConfiguration((_, config) =>
            {
                config.SetBasePath(AppDomain.CurrentDomain.BaseDirectory);
                config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            })
            .ConfigureServices((context, services) =>
            {
                var connectionString = context.Configuration
                    .GetConnectionString(AppConstants.ConfigKeys.ConnectionString)
                    ?? throw new InvalidOperationException("Connection string not configured.");

                // ── Persistence layer ──────────────────────────────────────
                services.AddPersistence(connectionString);

                // ── UI Services ────────────────────────────────────────────
                services.AddSingleton<INavigationService, NavigationService>();
                services.AddSingleton<IDialogService, DialogService>();
                services.AddSingleton<ICurrentUserService, CurrentUserService>();
                services.AddSingleton<ThemeService>();

                // ── Windows (Singleton — only one shell exists) ────────────
                services.AddSingleton<MainWindow>();

                // ── ViewModels (Shell is Singleton, others are Transient) ──
                services.AddSingleton<ShellViewModel>();
                services.AddTransient<LoginViewModel>();
                services.AddTransient<DashboardViewModel>();
                services.AddTransient<CategoriesViewModel>();
                services.AddTransient<MenuViewModel>();
                services.AddTransient<TablesViewModel>();
                services.AddTransient<BillingViewModel>();
                services.AddTransient<InventoryViewModel>();
                services.AddTransient<ReportsViewModel>();
                services.AddTransient<CustomersViewModel>();
                services.AddTransient<EmployeesViewModel>();
                services.AddTransient<SettingsViewModel>();
            });
}
