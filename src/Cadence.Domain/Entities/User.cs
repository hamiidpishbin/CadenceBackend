using Cadence.Domain.Common;

namespace Cadence.Domain.Entities;

public class User : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Team { get; set; } = string.Empty;

    public ICollection<Sprint> Sprints { get; set; } = new List<Sprint>();
    public ICollection<CadenceTask> AssignedTasks { get; set; } = new List<CadenceTask>();
}
