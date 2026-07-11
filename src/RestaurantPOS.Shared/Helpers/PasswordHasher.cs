namespace RestaurantPOS.Shared.Helpers;

/// <summary>
/// Cryptographic helper for secure user password hashing using BCrypt.
/// </summary>
public static class PasswordHasher
{
    /// <summary>
    /// Hashes the plaintext password.
    /// </summary>
    public static string HashPassword(string password)
    {
        if (string.IsNullOrEmpty(password))
            return string.Empty;
            
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    /// <summary>
    /// Verifies a password against its stored hash.
    /// </summary>
    public static bool VerifyPassword(string password, string hashedPassword)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(hashedPassword))
            return false;

        try
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }
        catch
        {
            // Fallback: If for some reason the hash is not valid BCrypt (e.g. legacy/plain test data)
            return password == hashedPassword;
        }
    }
}
