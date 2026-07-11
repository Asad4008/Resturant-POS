namespace RestaurantPOS.Application.Interfaces.Services;

/// <summary>
/// Navigation service abstraction.
/// 
/// WHY abstract navigation?
/// - ViewModels must not know about View types (MVVM rule)
/// - In unit tests, navigation calls can be verified without a UI
/// - The implementation (ContentControl swap) can change without touching ViewModels
/// </summary>
public interface INavigationService
{
    /// <summary>Navigate to a view by route name (AppConstants.Routes).</summary>
    void NavigateTo(string route);

    /// <summary>Navigate with a parameter (e.g., orderId for editing).</summary>
    void NavigateTo(string route, object parameter);

    /// <summary>Navigate back to the previous view.</summary>
    void GoBack();

    /// <summary>Returns true if there is a previous view to go back to.</summary>
    bool CanGoBack { get; }

    /// <summary>The current active route name.</summary>
    string CurrentRoute { get; }
}

/// <summary>
/// Dialog service abstraction — prevents ViewModels from creating MessageBox
/// or opening windows directly (which breaks MVVM testability).
/// </summary>
public interface IDialogService
{
    /// <summary>Shows an information popup.</summary>
    void ShowMessage(string title, string message);

    /// <summary>Shows an error popup.</summary>
    void ShowError(string title, string message);

    /// <summary>Shows a confirmation dialog. Returns true if user confirmed.</summary>
    Task<bool> ShowConfirmationAsync(string title, string message);

    /// <summary>Shows a snackbar / toast notification (non-blocking).</summary>
    void ShowSnackbar(string message, bool isSuccess = true);
}

/// <summary>
/// Provides identity of the currently logged-in user.
/// WHY abstracted? Each service can call ICurrentUserService without
/// knowing how authentication works — enables testing with mock users.
/// </summary>
public interface ICurrentUserService
{
    Guid UserId      { get; }
    string Username  { get; }
    string FullName  { get; }
    string Role      { get; }
    bool IsLoggedIn  { get; }
    bool IsInRole(string role);
}
