using Cadence.Application.DTOs;
using Cadence.Application.Interfaces;
using Cadence.Domain.Entities;
using Cadence.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cadence.Application.Features.Tasks;

public record CreateTaskCommand(string Title, string Type, string Priority, Guid SprintId, Guid? AssigneeId, string Notes, Guid UserId) : IRequest<TaskDto>;
public record UpdateTaskCommand(Guid TaskId, string Title, string Type, string Status, string Priority, string Notes, Guid? AssigneeId, Guid UserId) : IRequest<TaskDto>;
public record DeleteTaskCommand(Guid TaskId, Guid UserId) : IRequest<bool>;
public record AddTodoCommand(Guid TaskId, string Text, Guid UserId) : IRequest<TodoItemDto>;
public record UpdateTodoCommand(Guid TaskId, Guid TodoId, string Text, bool IsDone, Guid UserId) : IRequest<TodoItemDto>;
public record DeleteTodoCommand(Guid TaskId, Guid TodoId, Guid UserId) : IRequest<bool>;

public class CreateTaskHandler(IApplicationDbContext db) : IRequestHandler<CreateTaskCommand, TaskDto>
{
    public async Task<TaskDto> Handle(CreateTaskCommand request, CancellationToken ct)
    {
        var sprint = await db.Sprints.FirstOrDefaultAsync(s => s.Id == request.SprintId && s.OwnerId == request.UserId, ct)
            ?? throw new KeyNotFoundException("Sprint not found.");

        var task = new CadenceTask
        {
            Title = request.Title,
            Type = Enum.Parse<TaskType>(request.Type, ignoreCase: true),
            Priority = Enum.Parse<TaskPriority>(request.Priority, ignoreCase: true),
            SprintId = request.SprintId,
            AssigneeId = request.AssigneeId,
            Notes = request.Notes
        };

        db.Tasks.Add(task);
        await db.SaveChangesAsync(ct);

        var created = await db.Tasks.Include(t => t.Todos).Include(t => t.Assignee).Include(t => t.Sprint)
            .FirstAsync(t => t.Id == task.Id, ct);
        return GetTasksBySprintHandler.ToDto(created);
    }
}

public class UpdateTaskHandler(IApplicationDbContext db) : IRequestHandler<UpdateTaskCommand, TaskDto>
{
    public async Task<TaskDto> Handle(UpdateTaskCommand request, CancellationToken ct)
    {
        var task = await db.Tasks.Include(t => t.Todos).Include(t => t.Assignee).Include(t => t.Sprint)
            .FirstOrDefaultAsync(t => t.Id == request.TaskId && t.Sprint.OwnerId == request.UserId, ct)
            ?? throw new KeyNotFoundException("Task not found.");

        task.Title = request.Title;
        task.Type = Enum.Parse<TaskType>(request.Type, ignoreCase: true);
        task.Status = Enum.Parse<Domain.Enums.TaskStatus>(request.Status.Replace("-", ""), ignoreCase: true);
        task.Priority = Enum.Parse<TaskPriority>(request.Priority, ignoreCase: true);
        task.Notes = request.Notes;
        task.AssigneeId = request.AssigneeId;
        task.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);
        return GetTasksBySprintHandler.ToDto(task);
    }
}

public class DeleteTaskHandler(IApplicationDbContext db) : IRequestHandler<DeleteTaskCommand, bool>
{
    public async Task<bool> Handle(DeleteTaskCommand request, CancellationToken ct)
    {
        var task = await db.Tasks.Include(t => t.Sprint)
            .FirstOrDefaultAsync(t => t.Id == request.TaskId && t.Sprint.OwnerId == request.UserId, ct)
            ?? throw new KeyNotFoundException("Task not found.");

        db.Tasks.Remove(task);
        await db.SaveChangesAsync(ct);
        return true;
    }
}

public class AddTodoHandler(IApplicationDbContext db) : IRequestHandler<AddTodoCommand, TodoItemDto>
{
    public async Task<TodoItemDto> Handle(AddTodoCommand request, CancellationToken ct)
    {
        var task = await db.Tasks.Include(t => t.Sprint).Include(t => t.Todos)
            .FirstOrDefaultAsync(t => t.Id == request.TaskId && t.Sprint.OwnerId == request.UserId, ct)
            ?? throw new KeyNotFoundException("Task not found.");

        var order = task.Todos.Any() ? task.Todos.Max(td => td.Order) + 1 : 0;
        var todo = new TodoItem { Text = request.Text, TaskId = request.TaskId, Order = order };

        db.TodoItems.Add(todo);
        await db.SaveChangesAsync(ct);
        return new TodoItemDto(todo.Id, todo.Text, todo.IsDone, todo.Order);
    }
}

public class UpdateTodoHandler(IApplicationDbContext db) : IRequestHandler<UpdateTodoCommand, TodoItemDto>
{
    public async Task<TodoItemDto> Handle(UpdateTodoCommand request, CancellationToken ct)
    {
        var todo = await db.TodoItems.Include(td => td.Task).ThenInclude(t => t.Sprint)
            .FirstOrDefaultAsync(td => td.Id == request.TodoId && td.TaskId == request.TaskId && td.Task.Sprint.OwnerId == request.UserId, ct)
            ?? throw new KeyNotFoundException("Todo not found.");

        todo.Text = request.Text;
        todo.IsDone = request.IsDone;
        todo.Task.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        return new TodoItemDto(todo.Id, todo.Text, todo.IsDone, todo.Order);
    }
}

public class DeleteTodoHandler(IApplicationDbContext db) : IRequestHandler<DeleteTodoCommand, bool>
{
    public async Task<bool> Handle(DeleteTodoCommand request, CancellationToken ct)
    {
        var todo = await db.TodoItems.Include(td => td.Task).ThenInclude(t => t.Sprint)
            .FirstOrDefaultAsync(td => td.Id == request.TodoId && td.TaskId == request.TaskId && td.Task.Sprint.OwnerId == request.UserId, ct)
            ?? throw new KeyNotFoundException("Todo not found.");

        db.TodoItems.Remove(todo);
        await db.SaveChangesAsync(ct);
        return true;
    }
}
