using Cadence.Application.Interfaces;
using Cadence.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cadence.Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options), IApplicationDbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Sprint> Sprints => Set<Sprint>();
    public DbSet<CadenceTask> Tasks => Set<CadenceTask>();
    public DbSet<TodoItem> TodoItems => Set<TodoItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
