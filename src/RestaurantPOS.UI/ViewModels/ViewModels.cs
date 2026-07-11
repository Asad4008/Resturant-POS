using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RestaurantPOS.Application.Interfaces.Services;
using RestaurantPOS.UI.Services;
using RestaurantPOS.Shared.Constants;
using System.Collections.ObjectModel;

namespace RestaurantPOS.UI.ViewModels;

/// <summary>
/// Base class for all ViewModels.
/// 
/// WHY inherit ObservableObject (CommunityToolkit)?
/// - Source-generates INotifyPropertyChanged boilerplate
/// - [ObservableProperty] generates the property + backing field + notifications
/// - [RelayCommand] generates ICommand from a method with one attribute
/// - Zero manual PropertyChanged calls = zero bugs from typos in property names
/// 
/// Every ViewModel in the system inherits this to get:
/// - IsLoading state (for UI spinners)
/// - ErrorMessage state (for inline error display)
/// - PageTitle (for shell breadcrumb)
/// - LoadAsync virtual (called on navigation)
/// - Cleanup virtual (called on navigation away)
/// </summary>
public abstract partial class BaseViewModel : ObservableObject
{
    [ObservableProperty]
    private string _pageTitle = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotLoading))]
    private bool _isLoading = false;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _hasError = false;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public bool IsNotLoading => !IsLoading;

    /// <summary>
    /// Called when the ViewModel is navigated to.
    /// Override in subclasses to load initial data.
    /// </summary>
    public virtual Task LoadAsync() => Task.CompletedTask;

    /// <summary>
    /// Called when the user navigates away from this view.
    /// Override to clean up subscriptions, cancel tokens, etc.
    /// </summary>
    public virtual Task UnloadAsync() => Task.CompletedTask;

    /// <summary>
    /// Shows an error and logs it. Call from catch blocks in commands.
    /// </summary>
    protected void SetError(string message)
    {
        ErrorMessage = message;
        HasError = true;
    }

    /// <summary>Clears any visible error state.</summary>
    protected void ClearError()
    {
        ErrorMessage = string.Empty;
        HasError = false;
    }

    /// <summary>
    /// Wraps an async operation with loading state management and error handling.
    /// Reduces try/catch/finally boilerplate in every command.
    /// </summary>
    protected async Task ExecuteAsync(Func<Task> operation, string? errorPrefix = null)
    {
        IsLoading = true;
        ClearError();
        try
        {
            await operation();
        }
        catch (Exception ex)
        {
            var prefix = errorPrefix ?? "An error occurred";
            SetError($"{prefix}: {ex.Message}");
            System.Diagnostics.Debug.WriteLine(ex);
        }
        finally
        {
            IsLoading = false;
        }
    }
}

// ═══════════════════════════════════════════════════════════════════════════════
// PLACEHOLDER VIEWMODELS — Full implementation done in each respective phase
// Each is registered in DI (App.xaml.cs) and mapped to a View via DataTemplate.
// ═══════════════════════════════════════════════════════════════════════════════

public partial class ShellViewModel : BaseViewModel
{
    private readonly INavigationService _navigation;
    private readonly ICurrentUserService _currentUser;
    private readonly ThemeService _themeService;

    [ObservableProperty] private bool _isSidebarExpanded = true;
    [ObservableProperty] private object? _currentView;

    public string CurrentUserName => _currentUser.IsLoggedIn ? _currentUser.FullName : "Guest";
    public string CurrentUserRole => _currentUser.IsLoggedIn ? _currentUser.Role : string.Empty;
    public bool IsUserLoggedIn => _currentUser.IsLoggedIn;

    public void UpdateUserStatus()
    {
        OnPropertyChanged(nameof(CurrentUserName));
        OnPropertyChanged(nameof(CurrentUserRole));
        OnPropertyChanged(nameof(IsUserLoggedIn));
    }

    public ShellViewModel(
        INavigationService navigation,
        ICurrentUserService currentUser,
        ThemeService themeService)
    {
        _navigation  = navigation;
        _currentUser = currentUser;
        _themeService = themeService;
        PageTitle    = "Dashboard";

        // Subscribe to navigation changes
        if (navigation is Services.NavigationService nav)
            nav.ViewChanged += OnViewChanged;
    }

    private void OnViewChanged(object viewModel)
    {
        CurrentView = viewModel;
        // Update breadcrumb title from the navigated ViewModel
        if (viewModel is BaseViewModel vm)
            PageTitle = vm.PageTitle;
    }

    [RelayCommand]
    private void NavigateTo(string route) => _navigation.NavigateTo(route);

    [RelayCommand]
    private void ToggleSidebar() => IsSidebarExpanded = !IsSidebarExpanded;

    [RelayCommand]
    private void ToggleTheme() => _themeService.Toggle();

    [RelayCommand]
    private void Logout()
    {
        if (_currentUser is Services.CurrentUserService service)
        {
            service.ClearUser();
            UpdateUserStatus();
            _navigation.NavigateTo(AppConstants.Routes.Login);
        }
    }
}

public partial class DashboardViewModel : BaseViewModel { public DashboardViewModel() { PageTitle = "Dashboard"; } }
public partial class CategoriesViewModel : BaseViewModel { public CategoriesViewModel() { PageTitle = "Categories"; } }
public partial class MenuViewModel : BaseViewModel { public MenuViewModel() { PageTitle = "Menu Management"; } }
public partial class ReportsViewModel : BaseViewModel { public ReportsViewModel() { PageTitle = "Reports & Analytics"; } }
public partial class CustomersViewModel : BaseViewModel { public CustomersViewModel() { PageTitle = "Customer Management"; } }
public partial class EmployeesViewModel : BaseViewModel { public EmployeesViewModel() { PageTitle = "Employee Management"; } }

