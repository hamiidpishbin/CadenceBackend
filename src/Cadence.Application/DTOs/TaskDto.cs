using Cadence.Domain.Enums;

namespace Cadence.Application.DTOs;

public record TodoItemDto(Guid Id, string Text, bool IsDone, int Order);

public record TaskDto(
    Guid Id,
    string Title,
    string Type,
    string Status,
    string Priority,
    string Notes,
    Guid SprintId,
    Guid? AssigneeId,
    string? AssigneeName,
    List<TodoItemDto> Todos,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record CreateTaskRequest(
    string Title,
    string Type,
    string Priority,
    Guid SprintId,
    Guid? AssigneeId,
    string Notes = ""
);

public record UpdateTaskRequest(
    string Title,
    string Type,
    string Status,
    string Priority,
    string Notes,
    Guid? AssigneeId
);

public record CreateTodoRequest(string Text);

public record UpdateTodoRequest(string Text, bool IsDone);
