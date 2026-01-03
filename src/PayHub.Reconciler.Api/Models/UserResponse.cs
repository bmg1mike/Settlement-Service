namespace PayHub.Reconciler.Api.Models;

/// <summary>
/// Response model for user operations
/// </summary>
public class UserResponse
{
    /// <summary>
    /// The unique identifier for the user
    /// </summary>
    /// <example>123e4567-e89b-12d3-a456-426614174000</example>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// The user's full name
    /// </summary>
    /// <example>John Doe</example>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The user's email address
    /// </summary>
    /// <example>john.doe@example.com</example>
    public string Email { get; set; } = string.Empty;
}
