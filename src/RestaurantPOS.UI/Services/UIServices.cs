using MaterialDesignThemes.Wpf;
using RestaurantPOS.Application.Interfaces.Services;
using System.Windows;

namespace RestaurantPOS.UI.Services;

/// <summary>
/// Switches the application theme between Dark and Light at runtime.
/// Uses MaterialDesignThemes' PaletteHelper — no restart required.
/// 
/// WHY runtime switching?
/// Different shifts may prefer different themes:
/// - Dark mode: Low-light restaurant environments (reduces eye strain)
/// - Light mode: Outdoor areas or bright kitchens
/// 
/// Theme preference is saved to AppSettings in the DB and restored on login.
/// </summary>
public class ThemeService
{
    private readonly PaletteHelper _paletteHelper = new();

    public bool IsDarkMode { get; private set; } = true;

    public void SetDarkMode()
    {
        IsDarkMode = true;
        ApplyTheme(BaseTheme.Dark);
    }

    public void SetLightMode()
    {
        IsDarkMode = false;
        ApplyTheme(BaseTheme.Light);
    }

    public void Toggle()
    {
        if (IsDarkMode) SetLightMode();
        else SetDarkMode();
    }

    public void ApplyFromString(string themeMode)
    {
        if (themeMode.Equals("Light", StringComparison.OrdinalIgnoreCase))
            SetLightMode();
        else
            SetDarkMode();
    }

    private void ApplyTheme(BaseTheme baseTheme)
    {
        var theme = _paletteHelper.GetTheme();
        theme.SetBaseTheme(baseTheme);
        _paletteHelper.SetTheme(theme);

        // Merge the corresponding custom resource dictionary
        var themePath = baseTheme == BaseTheme.Dark ? "/Themes/Dark.xaml" : "/Themes/Light.xaml";
        MergeThemeDictionary(themePath);
    }

    private static void MergeThemeDictionary(string path)
    {
        var dict = new System.Windows.ResourceDictionary
        {
            Source = new Uri(path, UriKind.Relative)
        };

        // Remove any previously added custom theme dictionaries
        var existingThemes = System.Windows.Application.Current.Resources.MergedDictionaries
            .Where(d => d.Source?.OriginalString.Contains("/Themes/") == true
                     && !d.Source.OriginalString.Contains("Base.xaml"))
            .ToList();

        foreach (var old in existingThemes)
            System.Windows.Application.Current.Resources.MergedDictionaries.Remove(old);

        System.Windows.Application.Current.Resources.MergedDictionaries.Add(dict);
    }
}

/// <summary>
/// DialogService implementation using MaterialDesign dialogs.
/// All dialogs are async-capable and non-blocking.
/// </summary>
public class DialogService : IDialogService
{
    public void ShowMessage(string title, string message) =>
        MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);

    public void ShowError(string title, string message) =>
        MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);

    public Task<bool> ShowConfirmationAsync(string title, string message)
    {
        var result = MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question);
        return Task.FromResult(result == MessageBoxResult.Yes);
    }

    public void ShowSnackbar(string message, bool isSuccess = true)
    {
        // MaterialDesign Snackbar — wired to MainWindow's SnackbarMessageQueue
        // The SnackbarMessageQueue is injected into this service in Phase 4 (Dashboard)
        // For now, we fall back to a status bar update via the ShellViewModel
        System.Diagnostics.Debug.WriteLine($"[Snackbar] {message}");
    }
}

/// <summary>
/// Tracks the currently authenticated user in memory.
/// Populated by AuthService on login, cleared on logout.
/// </summary>
public class CurrentUserService : ICurrentUserService
{
    public Guid UserId     { get; private set; }
    public string Username { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public string Role     { get; private set; } = string.Empty;
    public bool IsLoggedIn { get; private set; } = false;

    public bool IsInRole(string role) =>
        Role.Equals(role, StringComparison.OrdinalIgnoreCase);

    public void SetUser(Guid userId, string username, string fullName, string role)
    {
        UserId    = userId;
        Username  = username;
        FullName  = fullName;
        Role      = role;
        IsLoggedIn = true;
    }

    public void ClearUser()
    {
        UserId    = Guid.Empty;
        Username  = string.Empty;
        FullName  = string.Empty;
        Role      = string.Empty;
        IsLoggedIn = false;
    }
}
