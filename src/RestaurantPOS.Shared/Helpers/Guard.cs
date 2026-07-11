namespace RestaurantPOS.Shared.Helpers;

/// <summary>
/// Argument guard clauses — validates inputs at method boundaries.
/// 
/// WHY: Instead of scattered if/throw blocks, every entry point calls
/// Guard.Against.Null(x), Guard.Against.NegativeOrZero(price), etc.
/// This enforces the "fail fast" principle and surfaces bugs at the boundary
/// rather than deep inside business logic.
/// </summary>
public static class Guard
{
    public static class Against
    {
        /// <summary>Throws if value is null.</summary>
        public static T Null<T>(T? value, string paramName) where T : class
        {
            if (value is null)
                throw new ArgumentNullException(paramName, $"'{paramName}' must not be null.");
            return value;
        }

        /// <summary>Throws if string is null or whitespace.</summary>
        public static string NullOrWhiteSpace(string? value, string paramName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"'{paramName}' must not be null or whitespace.", paramName);
            return value;
        }

        /// <summary>Throws if decimal is negative or zero.</summary>
        public static decimal NegativeOrZero(decimal value, string paramName)
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(paramName, value, $"'{paramName}' must be greater than zero.");
            return value;
        }

        /// <summary>Throws if integer is negative.</summary>
        public static int Negative(int value, string paramName)
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(paramName, value, $"'{paramName}' must not be negative.");
            return value;
        }

        /// <summary>Throws if collection is null or empty.</summary>
        public static IEnumerable<T> NullOrEmpty<T>(IEnumerable<T>? value, string paramName)
        {
            if (value is null || !value.Any())
                throw new ArgumentException($"'{paramName}' must not be null or empty.", paramName);
            return value;
        }

        /// <summary>Throws if value is the default for its type (e.g., Guid.Empty, 0).</summary>
        public static T Default<T>(T value, string paramName) where T : struct
        {
            if (EqualityComparer<T>.Default.Equals(value, default))
                throw new ArgumentException($"'{paramName}' must not be the default value.", paramName);
            return value;
        }

        /// <summary>Throws if string exceeds max length.</summary>
        public static string ExceedsLength(string? value, int maxLength, string paramName)
        {
            if (value is not null && value.Length > maxLength)
                throw new ArgumentException($"'{paramName}' must not exceed {maxLength} characters.", paramName);
            return value ?? string.Empty;
        }
    }
}
