namespace TaskManagement.Domain.Entities.Common;

/// <summary>
/// Base entity with common properties shared across all domain entities.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
