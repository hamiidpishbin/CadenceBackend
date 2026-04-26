using Cadence.Application.DTOs;
using Cadence.Application.Interfaces;
using Cadence.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cadence.Application.Features.Sprints;

public record CreateSprintCommand(string Name, DateOnly StartDate, DateOnly EndDate, string Description, bool IsCurrent, Guid UserId) : IRequest<SprintDto>;
public record UpdateSprintCommand(Guid Id, string Name, DateOnly StartDate, DateOnly EndDate, string Description, bool IsCurrent, Guid UserId) : IRequest<SprintDto>;
public record DeleteSprintCommand(Guid Id, Guid UserId) : IRequest<bool>;

public class CreateSprintHandler(IApplicationDbContext db) : IRequestHandler<CreateSprintCommand, SprintDto>
{
    public async Task<SprintDto> Handle(CreateSprintCommand request, CancellationToken ct)
    {
        if (request.IsCurrent)
        {
            var currentSprints = await db.Sprints.Where(s => s.OwnerId == request.UserId && s.IsCurrent).ToListAsync(ct);
            foreach (var s in currentSprints) s.IsCurrent = false;
        }

        var sprint = new Sprint
        {
            Name = request.Name,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Description = request.Description,
            IsCurrent = request.IsCurrent,
            OwnerId = request.UserId
        };

        db.Sprints.Add(sprint);
        await db.SaveChangesAsync(ct);
        return GetSprintsHandler.ToDto(sprint);
    }
}

public class UpdateSprintHandler(IApplicationDbContext db) : IRequestHandler<UpdateSprintCommand, SprintDto>
{
    public async Task<SprintDto> Handle(UpdateSprintCommand request, CancellationToken ct)
    {
        var sprint = await db.Sprints.FirstOrDefaultAsync(s => s.Id == request.Id && s.OwnerId == request.UserId, ct)
            ?? throw new KeyNotFoundException("Sprint not found.");

        if (request.IsCurrent && !sprint.IsCurrent)
        {
            var currentSprints = await db.Sprints.Where(s => s.OwnerId == request.UserId && s.IsCurrent).ToListAsync(ct);
            foreach (var s in currentSprints) s.IsCurrent = false;
        }

        sprint.Name = request.Name;
        sprint.StartDate = request.StartDate;
        sprint.EndDate = request.EndDate;
        sprint.Description = request.Description;
        sprint.IsCurrent = request.IsCurrent;
        sprint.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);
        return GetSprintsHandler.ToDto(sprint);
    }
}

public class DeleteSprintHandler(IApplicationDbContext db) : IRequestHandler<DeleteSprintCommand, bool>
{
    public async Task<bool> Handle(DeleteSprintCommand request, CancellationToken ct)
    {
        var sprint = await db.Sprints.FirstOrDefaultAsync(s => s.Id == request.Id && s.OwnerId == request.UserId, ct)
            ?? throw new KeyNotFoundException("Sprint not found.");

        db.Sprints.Remove(sprint);
        await db.SaveChangesAsync(ct);
        return true;
    }
}
