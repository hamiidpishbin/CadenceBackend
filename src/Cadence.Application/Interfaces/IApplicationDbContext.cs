using Cadence.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cadence.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Sprint> Sprints { get; }
    DbSet<CadenceTask> Tasks { get; }
    DbSet<TodoItem> TodoItems { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
