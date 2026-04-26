using Cadence.Application.DTOs;
using Cadence.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cadence.Application.Features.Sprints;

public record GetSprintsQuery(Guid UserId) : IRequest<List<SprintDto>>;
public record GetSprintByIdQuery(Guid Id, Guid UserId) : IRequest<SprintDto?>;

public class GetSprintsHandler(IApplicationDbContext db) : IRequestHandler<GetSprintsQuery, List<SprintDto>>
{
    public async Task<List<SprintDto>> Handle(GetSprintsQuery request, CancellationToken ct)
    {
        return await db.Sprints
            .Where(s => s.OwnerId == request.UserId)
            .OrderByDescending(s => s.StartDate)
            .Select(s => ToDto(s))
            .ToListAsync(ct);
    }

    internal static SprintDto ToDto(Domain.Entities.Sprint s) =>
        new(s.Id, s.Name, s.StartDate, s.EndDate, s.Description, s.IsCurrent, s.OwnerId, s.CreatedAt, s.UpdatedAt);
}

public class GetSprintByIdHandler(IApplicationDbContext db) : IRequestHandler<GetSprintByIdQuery, SprintDto?>
{
    public async Task<SprintDto?> Handle(GetSprintByIdQuery request, CancellationToken ct)
    {
        var s = await db.Sprints.FirstOrDefaultAsync(s => s.Id == request.Id && s.OwnerId == request.UserId, ct);
        return s is null ? null : GetSprintsHandler.ToDto(s);
    }
}
