using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace PayHub.Reconciler.Common.Utilities;

/// <summary>
/// Common helper utilities for the application
/// </summary>
public static class Helper
{
    /// <summary>
    /// Generates a random alphanumeric string of specified length
    /// </summary>
    public static string GenerateRandomString(int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var random = new Random();
        return new string(Enumerable.Repeat(chars, length)
            .Select(s => s[random.Next(s.Length)]).ToArray());
    }

    /// <summary>
    /// Generates a cryptographically secure random string
    /// </summary>
    public static string GenerateSecureRandomString(int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        var data = new byte[length];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(data);
        
        return new string(data.Select(b => chars[b % chars.Length]).ToArray());
    }

    /// <summary>
    /// Attempts to parse JSON string to object
    /// </summary>
    public static async Task<T?> TryParseJsonAsync<T>(string json) where T : class
    {
        try
        {
            return await Task.Run(() => JsonSerializer.Deserialize<T>(json));
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Converts string to Base64
    /// </summary>
    public static string ToBase64(string text)
    {
        var bytes = Encoding.UTF8.GetBytes(text);
        return Convert.ToBase64String(bytes);
    }

    /// <summary>
    /// Converts Base64 string to plain text
    /// </summary>
    public static string FromBase64(string base64)
    {
        var bytes = Convert.FromBase64String(base64);
        return Encoding.UTF8.GetString(bytes);
    }

    /// <summary>
    /// Validates email address format
    /// </summary>
    public static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Truncates string to specified length with ellipsis
    /// </summary>
    public static string Truncate(string value, int maxLength, string suffix = "...")
    {
        if (string.IsNullOrEmpty(value) || value.Length <= maxLength)
            return value;

        return value[..(maxLength - suffix.Length)] + suffix;
    }

    /// <summary>
    /// Converts object to JSON string
    /// </summary>
    public static string ToJson<T>(T obj, bool indented = false)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = indented,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
        
        return JsonSerializer.Serialize(obj, options);
    }

    /// <summary>
    /// Computes SHA256 hash of input string
    /// </summary>
    public static string ComputeSha256Hash(string input)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(input);
        var hash = sha256.ComputeHash(bytes);
        
        return Convert.ToHexString(hash).ToLower();
    }

    /// <summary>
    /// Retries an operation with exponential backoff
    /// </summary>
    public static async Task<T> RetryAsync<T>(
        Func<Task<T>> operation,
        int maxRetries = 3,
        int initialDelayMs = 100)
    {
        var retryCount = 0;
        
        while (true)
        {
            try
            {
                return await operation();
            }
            catch when (retryCount < maxRetries)
            {
                retryCount++;
                var delay = initialDelayMs * (int)Math.Pow(2, retryCount - 1);
                await Task.Delay(delay);
            }
        }
    }
}
