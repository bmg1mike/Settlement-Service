namespace PayHub.Reconciler.Domain.Entities;

/// <summary>
/// Base entity with common properties for all entities in the system.
/// </summary>
public abstract class BaseEntity
{
    protected BaseEntity()
    {
        Id = Guid.NewGuid();
        DateCreated = DateTimeOffset.UtcNow;
        DateModified = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; protected set; }
    public DateTimeOffset DateCreated { get; protected set; }
    public DateTimeOffset DateModified { get; protected set; }
    public bool IsDeleted { get; protected set; }
    public string? DeletedBy { get; protected set; }
    public string? CreatedBy { get; protected set; }
    public string? ModifiedBy { get; protected set; }

    /// <summary>
    /// Marks the entity as deleted (soft delete).
    /// </summary>
    public virtual void Delete(string? deletedBy = null)
    {
        IsDeleted = true;
        DeletedBy = deletedBy;
        DateModified = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Restores a deleted entity.
    /// </summary>
    public virtual void Restore()
    {
        IsDeleted = false;
        DeletedBy = null;
        DateModified = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Updates the modification timestamp and modifier.
    /// </summary>
    protected void UpdateModified(string? modifiedBy = null)
    {
        DateModified = DateTimeOffset.UtcNow;
        ModifiedBy = modifiedBy;
    }
}
