using Cadence.Application.DTOs;
using Cadence.Application.Interfaces;
using Cadence.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cadence.Application.Features.Tasks;

public record GetTasksBySprintQuery(Guid SprintId, Guid UserId) : IRequest<List<TaskDto>>;
public record GetTaskByIdQuery(Guid TaskId, Guid UserId) : IRequest<TaskDto?>;

public class GetTasksBySprintHandler(IApplicationDbContext db) : IRequestHandler<GetTasksBySprintQuery, List<TaskDto>>
{
    public async Task<List<TaskDto>> Handle(GetTasksBySprintQuery request, CancellationToken ct)
    {
        return await db.Tasks
            .Include(t => t.Todos)
            .Include(t => t.Assignee)
            .Include(t => t.Sprint)
            .Where(t => t.SprintId == request.SprintId && t.Sprint.OwnerId == request.UserId)
            .OrderBy(t => t.CreatedAt)
            .Select(t => ToDto(t))
            .ToListAsync(ct);
    }

    internal static TaskDto ToDto(CadenceTask t) => new(
        t.Id, t.Title, t.Type.ToString().ToLower(), t.Status.ToString().ToLower(),
        t.Priority.ToString().ToLower(), t.Notes, t.SprintId, t.AssigneeId,
        t.Assignee?.Name,
        t.Todos.OrderBy(td => td.Order).Select(td => new TodoItemDto(td.Id, td.Text, td.IsDone, td.Order)).ToList(),
        t.CreatedAt, t.UpdatedAt
    );
}

public class GetTaskByIdHandler(IApplicationDbContext db) : IRequestHandler<GetTaskByIdQuery, TaskDto?>
{
    public async Task<TaskDto?> Handle(GetTaskByIdQuery request, CancellationToken ct)
    {
        var t = await db.Tasks
            .Include(t => t.Todos)
            .Include(t => t.Assignee)
            .Include(t => t.Sprint)
            .FirstOrDefaultAsync(t => t.Id == request.TaskId && t.Sprint.OwnerId == request.UserId, ct);
        return t is null ? null : GetTasksBySprintHandler.ToDto(t);
    }
}
