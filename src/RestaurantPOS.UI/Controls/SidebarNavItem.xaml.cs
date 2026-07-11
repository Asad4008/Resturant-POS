using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;

namespace RestaurantPOS.UI.Controls;

/// <summary>
/// Reusable sidebar navigation item control.
/// Shows icon + label when expanded, icon only when collapsed.
/// 
/// WHY a UserControl instead of a DataTemplate?
/// We need:
///   - DependencyProperties for Icon, Label, Route, IsExpanded
///   - Active state visual feedback tied to NavigationService's CurrentRoute
///   - Smooth width animation on collapse/expand
/// These requirements make a typed UserControl the cleanest approach.
/// </summary>
public partial class SidebarNavItem : UserControl
{
    public static readonly DependencyProperty IconProperty =
        DependencyProperty.Register(nameof(Icon), typeof(string), typeof(SidebarNavItem),
            new PropertyMetadata("Circle"));

    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(SidebarNavItem),
            new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty RouteProperty =
        DependencyProperty.Register(nameof(Route), typeof(string), typeof(SidebarNavItem),
            new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty CommandProperty =
        DependencyProperty.Register(nameof(Command), typeof(ICommand), typeof(SidebarNavItem),
            new PropertyMetadata(null));

    public static readonly DependencyProperty IsExpandedProperty =
        DependencyProperty.Register(nameof(IsExpanded), typeof(bool), typeof(SidebarNavItem),
            new PropertyMetadata(true, OnIsExpandedChanged));

    public static readonly DependencyProperty IsActiveProperty =
        DependencyProperty.Register(nameof(IsActive), typeof(bool), typeof(SidebarNavItem),
            new PropertyMetadata(false));

    public string Icon
    {
        get => (string)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public string Route
    {
        get => (string)GetValue(RouteProperty);
        set => SetValue(RouteProperty, value);
    }

    public ICommand Command
    {
        get => (ICommand)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public bool IsExpanded
    {
        get => (bool)GetValue(IsExpandedProperty);
        set => SetValue(IsExpandedProperty, value);
    }

    public bool IsActive
    {
        get => (bool)GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }

    public SidebarNavItem() => InitializeComponent();

    private void NavButton_Click(object sender, RoutedEventArgs e)
    {
        if (Command?.CanExecute(Route) == true)
            Command.Execute(Route);
    }

    private static void OnIsExpandedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        // Label visibility is handled in XAML via binding
        // Animate is done via Storyboard triggers in XAML
    }
}
