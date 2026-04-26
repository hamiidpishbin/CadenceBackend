using Cadence.Domain.Common;
using Cadence.Domain.Enums;

namespace Cadence.Domain.Entities;

public class CadenceTask : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public TaskType Type { get; set; } = TaskType.Feature;
    public Enums.TaskStatus Status { get; set; } = Enums.TaskStatus.Todo;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public string Notes { get; set; } = string.Empty;
    public Guid SprintId { get; set; }
    public Guid? AssigneeId { get; set; }

    public Sprint Sprint { get; set; } = null!;
    public User? Assignee { get; set; }
    public ICollection<TodoItem> Todos { get; set; } = new List<TodoItem>();
}
