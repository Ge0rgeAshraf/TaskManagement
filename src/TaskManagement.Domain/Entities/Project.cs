using TaskManagement.Domain.Entities.Common;

namespace TaskManagement.Domain.Entities;

/// <summary>
/// Represents a project that contains task items.
/// </summary>
public class Project : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid UserId { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
