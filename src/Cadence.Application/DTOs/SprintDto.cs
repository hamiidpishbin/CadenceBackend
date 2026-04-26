namespace Cadence.Application.DTOs;

public record SprintDto(
    Guid Id,
    string Name,
    DateOnly StartDate,
    DateOnly EndDate,
    string Description,
    bool IsCurrent,
    Guid OwnerId,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record CreateSprintRequest(string Name, DateOnly StartDate, DateOnly EndDate, string Description, bool IsCurrent = false);

public record UpdateSprintRequest(string Name, DateOnly StartDate, DateOnly EndDate, string Description, bool IsCurrent);
