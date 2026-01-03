namespace PayHub.Reconciler.Domain.Entities;

/// <summary>
/// Sample User entity
/// </summary>
public class User : BaseEntity
{
    private User() : base() { }

    public User(string name, string email, string? createdBy = null) : base()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));
        ArgumentException.ThrowIfNullOrWhiteSpace(email, nameof(email));

        Name = name;
        Email = email;
        CreatedBy = createdBy;
    }

    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;

    public void UpdateName(string name, string? modifiedBy = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));
        Name = name;
        UpdateModified(modifiedBy);
    }

    public void UpdateEmail(string email, string? modifiedBy = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email, nameof(email));
        Email = email;
        UpdateModified(modifiedBy);
    }
}
