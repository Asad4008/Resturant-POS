using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace RestaurantPOS.UI.Converters;

/// <summary>
/// Converts bool to Visibility.
/// true → Visible, false → Collapsed (default)
/// Used extensively for sidebar labels, section headers, etc.
/// </summary>
[ValueConversion(typeof(bool), typeof(Visibility))]
public class BoolToVisibilityConverter : IValueConverter
{
    public bool Invert { get; set; } = false;

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var boolValue = value is bool b && b;
        if (Invert) boolValue = !boolValue;
        return boolValue ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is Visibility v && v == Visibility.Visible;
}

/// <summary>
/// Converts sidebar expanded state to pixel width.
/// Expanded = 220px, Collapsed = 56px (icon only).
/// WHY not a trigger? The animated width is smoother via a converter
/// tied to a DoubleAnimation in the sidebar Border.
/// </summary>
[ValueConversion(typeof(bool), typeof(double))]
public class BoolToSidebarWidthConverter : IValueConverter
{
    public double ExpandedWidth  { get; set; } = 220;
    public double CollapsedWidth { get; set; } = 56;

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is bool b && b ? ExpandedWidth : CollapsedWidth;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}

/// <summary>
/// Converts a decimal to a currency string: 1500.5 → "Rs. 1,500.50"
/// Used in cart totals, item prices, reports.
/// </summary>
[ValueConversion(typeof(decimal), typeof(string))]
public class CurrencyConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is decimal d) return $"Rs. {d:N2}";
        if (value is double dbl) return $"Rs. {dbl:N2}";
        return "Rs. 0.00";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        decimal.TryParse(value?.ToString()?.Replace("Rs.", "").Trim(), out var result)
            ? result : 0m;
}

/// <summary>
/// Converts null/empty string to a fallback "N/A" or specified default.
/// Used in customer phone, address fields that may be empty.
/// </summary>
[ValueConversion(typeof(string), typeof(string))]
public class NullToDefaultConverter : IValueConverter
{
    public string Default { get; set; } = "N/A";

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        string.IsNullOrWhiteSpace(value?.ToString()) ? Default : value.ToString()!;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        value;
}

/// <summary>
/// Converts an integer quantity to a color:
/// 0 = Red (out of stock), &lt;= threshold = Orange, > threshold = Green.
/// Used in Inventory module.
/// </summary>
[ValueConversion(typeof(int), typeof(System.Windows.Media.Brush))]
public class StockLevelColorConverter : IValueConverter
{
    public int LowThreshold { get; set; } = 10;

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var qty = value is decimal d ? d : (value is int i ? i : 0);
        if (qty <= 0)  return new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(239, 68, 68));   // Red
        if (qty <= LowThreshold) return new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(245, 158, 11)); // Amber
        return new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(16, 185, 129));  // Green
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        Binding.DoNothing;
}
