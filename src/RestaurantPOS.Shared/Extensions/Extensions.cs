namespace RestaurantPOS.Shared.Extensions;

/// <summary>
/// String extension methods used across all layers.
/// WHY: Keeps string manipulation logic DRY and discoverable
/// without polluting domain or application code with utilities.
/// </summary>
public static class StringExtensions
{
    /// <summary>Returns true if the string is null or whitespace.</summary>
    public static bool IsNullOrEmpty(this string? value) =>
        string.IsNullOrWhiteSpace(value);

    /// <summary>Truncates a string to maxLength and appends "..." if truncated.</summary>
    public static string Truncate(this string value, int maxLength, string suffix = "...")
    {
        if (string.IsNullOrEmpty(value) || value.Length <= maxLength) return value;
        return string.Concat(value.AsSpan(0, maxLength - suffix.Length), suffix);
    }

    /// <summary>Converts "camelCase" or "PascalCase" to "Camel Case" / "Pascal Case".</summary>
    public static string ToHumanReadable(this string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return value;
        return System.Text.RegularExpressions.Regex.Replace(value, "(\\B[A-Z])", " $1");
    }

    /// <summary>Masks a phone number: 0300-1234567 → 0300-***4567</summary>
    public static string MaskPhone(this string phone)
    {
        if (phone.Length < 4) return phone;
        var start = phone.AsSpan(0, phone.Length - 4);
        var end = phone.AsSpan(phone.Length - 4);
        
        var chars = new char[start.Length];
        for (int i = 0; i < start.Length; i++)
        {
            chars[i] = char.IsDigit(start[i]) ? '*' : start[i];
        }
        
        return string.Concat(new string(chars), end);
    }

    /// <summary>Formats a decimal as Pakistani Rupee: 1500 → "Rs. 1,500.00"</summary>
    public static string ToCurrencyString(this decimal value) =>
        $"Rs. {value:N2}";

    /// <summary>Returns the value or a fallback if null/empty.</summary>
    public static string OrDefault(this string? value, string fallback = "N/A") =>
        string.IsNullOrWhiteSpace(value) ? fallback : value;
}

/// <summary>
/// DateTime extensions for consistent formatting across the app.
/// </summary>
public static class DateTimeExtensions
{
    /// <summary>Returns friendly "Today", "Yesterday", or formatted date.</summary>
    public static string ToFriendlyDate(this DateTime date)
    {
        var today = DateTime.Today;
        if (date.Date == today) return "Today";
        if (date.Date == today.AddDays(-1)) return "Yesterday";
        return date.ToString(Constants.AppConstants.DateFormats.Display);
    }

    /// <summary>Returns true if the date is within the current business day.</summary>
    public static bool IsToday(this DateTime date) => date.Date == DateTime.Today;

    /// <summary>Returns the start of day (midnight).</summary>
    public static DateTime StartOfDay(this DateTime date) =>
        new(date.Year, date.Month, date.Day, 0, 0, 0, DateTimeKind.Local);

    /// <summary>Returns the end of day (23:59:59.999).</summary>
    public static DateTime EndOfDay(this DateTime date) =>
        new(date.Year, date.Month, date.Day, 23, 59, 59, 999, DateTimeKind.Local);
}

/// <summary>
/// IEnumerable extensions for collection operations.
/// </summary>
public static class EnumerableExtensions
{
    /// <summary>Executes action for each element. Mirrors List.ForEach on IEnumerable.</summary>
    public static void ForEach<T>(this IEnumerable<T> source, Action<T> action)
    {
        foreach (var item in source) action(item);
    }

    /// <summary>Returns a paged subset of a collection.</summary>
    public static IEnumerable<T> Paginate<T>(this IEnumerable<T> source, int page, int pageSize) =>
        source.Skip((page - 1) * pageSize).Take(pageSize);

    /// <summary>Safely returns an empty enumerable instead of null.</summary>
    public static IEnumerable<T> OrEmpty<T>(this IEnumerable<T>? source) =>
        source ?? Enumerable.Empty<T>();
}
