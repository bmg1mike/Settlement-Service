using System.Security.Cryptography;

namespace PayHub.Reconciler.Infrastructure.Services;

/// <summary>
/// Helper service for file operations including hash calculation
/// </summary>
public static class FileHashHelper
{
    /// <summary>
    /// Calculates SHA256 hash of a file
    /// </summary>
    public static async Task<string> CalculateFileHashAsync(string filePath, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"File not found: {filePath}");
        }

        using var stream = File.OpenRead(filePath);
        using var sha256 = SHA256.Create();

        var hashBytes = await sha256.ComputeHashAsync(stream, cancellationToken);
        return Convert.ToHexString(hashBytes);
    }

    /// <summary>
    /// Calculates SHA256 hash synchronously
    /// </summary>
    public static string CalculateFileHash(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"File not found: {filePath}");
        }

        using var stream = File.OpenRead(filePath);
        using var sha256 = SHA256.Create();

        var hashBytes = sha256.ComputeHash(stream);
        return Convert.ToHexString(hashBytes);
    }
}
