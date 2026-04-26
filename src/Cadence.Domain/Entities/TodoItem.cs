using Cadence.Domain.Common;

namespace Cadence.Domain.Entities;

public class TodoItem : BaseEntity
{
    public string Text { get; set; } = string.Empty;
    public bool IsDone { get; set; }
    public int Order { get; set; }
    public Guid TaskId { get; set; }

    public CadenceTask Task { get; set; } = null!;
}
