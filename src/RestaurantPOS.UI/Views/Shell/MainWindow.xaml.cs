using RestaurantPOS.Application.Interfaces.Services;
using RestaurantPOS.Shared.Constants;
using RestaurantPOS.UI.ViewModels;
using System.Windows;

namespace RestaurantPOS.UI.Views.Shell;

/// <summary>
/// Code-behind for MainWindow.
/// Kept intentionally thin — only window chrome logic belongs here.
/// All business logic lives in ShellViewModel.
/// </summary>
public partial class MainWindow : Window
{
    private readonly ShellViewModel _viewModel;
    private readonly INavigationService _navigation;

    public MainWindow(ShellViewModel viewModel, INavigationService navigation)
    {
        InitializeComponent();
        _viewModel  = viewModel;
        _navigation = navigation;
        DataContext = _viewModel;
    }

    protected override void OnContentRendered(EventArgs e)
    {
        base.OnContentRendered(e);

        // Navigate to Login on startup
        _navigation.NavigateTo(AppConstants.Routes.Login);
    }

    // ── Custom title bar window control ───────────────────────────────────
    private void TitleBar_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2)
            ToggleMaximize();
        else
            DragMove();
    }

    private void BtnMinimize_Click(object sender, RoutedEventArgs e) =>
        WindowState = WindowState.Minimized;

    private void BtnMaximize_Click(object sender, RoutedEventArgs e) =>
        ToggleMaximize();

    private void BtnClose_Click(object sender, RoutedEventArgs e) =>
        Close();

    private void ToggleMaximize() =>
        WindowState = WindowState == WindowState.Maximized
            ? WindowState.Normal
            : WindowState.Maximized;
}
