using RestaurantPOS.Application.Interfaces.Services;
using RestaurantPOS.Shared.Constants;
using RestaurantPOS.UI.ViewModels;
using System.Windows.Controls;

namespace RestaurantPOS.UI.Services;

/// <summary>
/// ViewModel-to-View navigation service.
/// Uses ContentControl + DataTemplate pattern — no Frame, no URI navigation.
/// 
/// HOW IT WORKS:
/// 1. MainWindow has a ContentControl bound to NavigationService.CurrentView
/// 2. NavigateTo("Dashboard") sets CurrentView = new DashboardViewModel()
/// 3. WPF's implicit DataTemplate maps DashboardViewModel → DashboardView
/// 4. The View is rendered automatically
/// 
/// WHY no Frame/NavigationWindow?
/// - Frame adds browser-style navigation history UI we don't want
/// - URI navigation is stringly-typed (refactoring breaks it silently)
/// - ViewModel-first navigation is fully testable without a UI
/// </summary>
public class NavigationService : INavigationService
{
    private readonly Stack<(string Route, object ViewModel)> _history = new();
    private readonly IServiceProvider _serviceProvider;

    // Raised when the current view changes — MainWindow binds to this
    public event Action<object>? ViewChanged;

    public string CurrentRoute { get; private set; } = string.Empty;
    public bool CanGoBack => _history.Count > 1;

    public NavigationService(IServiceProvider serviceProvider) =>
        _serviceProvider = serviceProvider;

    public void NavigateTo(string route) => NavigateTo(route, parameter: null!);

    public void NavigateTo(string route, object parameter)
    {
        var viewModel = ResolveViewModel(route);

        // Pass parameter to ViewModel if it supports it
        if (parameter is not null && viewModel is IParameterReceiver receiver)
            receiver.ReceiveParameter(parameter);

        CurrentRoute = route;
        _history.Push((route, viewModel));
        ViewChanged?.Invoke(viewModel);
    }

    public void GoBack()
    {
        if (!CanGoBack) return;

        _history.Pop(); // Remove current
        var (route, viewModel) = _history.Peek();
        CurrentRoute = route;
        ViewChanged?.Invoke(viewModel);
    }

    private object ResolveViewModel(string route) => route switch
    {
        AppConstants.Routes.Login      => _serviceProvider.GetService(typeof(LoginViewModel))!,
        AppConstants.Routes.Dashboard  => _serviceProvider.GetService(typeof(DashboardViewModel))!,
        AppConstants.Routes.Categories => _serviceProvider.GetService(typeof(CategoriesViewModel))!,
        AppConstants.Routes.Menu       => _serviceProvider.GetService(typeof(MenuViewModel))!,
        AppConstants.Routes.Tables     => _serviceProvider.GetService(typeof(TablesViewModel))!,
        AppConstants.Routes.Billing    => _serviceProvider.GetService(typeof(BillingViewModel))!,
        AppConstants.Routes.Inventory  => _serviceProvider.GetService(typeof(InventoryViewModel))!,
        AppConstants.Routes.Reports    => _serviceProvider.GetService(typeof(ReportsViewModel))!,
        AppConstants.Routes.Customers  => _serviceProvider.GetService(typeof(CustomersViewModel))!,
        AppConstants.Routes.Employees  => _serviceProvider.GetService(typeof(EmployeesViewModel))!,
        AppConstants.Routes.Settings   => _serviceProvider.GetService(typeof(SettingsViewModel))!,
        _ => throw new ArgumentException($"Unknown route: '{route}'")
    };
}

/// <summary>
/// Implemented by ViewModels that accept a navigation parameter.
/// Example: BillingViewModel receives an existing OrderId to resume.
/// </summary>
public interface IParameterReceiver
{
    void ReceiveParameter(object parameter);
}
