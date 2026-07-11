namespace RestaurantPOS.Domain.Entities;

/// <summary>
/// The root of every entity in the system.
/// 
/// WHY: All entities share Id (Guid), audit timestamps, and soft-delete flag.
/// Using Guid (not int auto-increment) avoids collision risks when merging
/// data from multiple POS terminals, enables offline record creation,
/// and keeps URLs non-guessable.
/// 
/// Soft delete (IsDeleted) is critical for a POS: you must NEVER hard-delete
/// an order, receipt, or menu item because it breaks historical reports.
/// </summary>
public abstract class BaseEntity
{
    /// <summary>Unique identifier — Guid for distributed safety.</summary>
    public Guid Id { get; protected set; } = Guid.NewGuid();

    /// <summary>UTC creation timestamp — always store UTC, display local.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>UTC last-modified timestamp — updated by EF Core interceptor.</summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Soft delete flag. Records are never physically deleted.
    /// EF Core global query filter ensures soft-deleted records are
    /// excluded from all queries automatically.
    /// </summary>
    public bool IsDeleted { get; set; } = false;

    /// <summary>Who created this record (userId for audit trail).</summary>
    public Guid? CreatedByUserId { get; set; }

    /// <summary>Who last modified this record.</summary>
    public Guid? UpdatedByUserId { get; set; }
}
