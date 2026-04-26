using System.Security.Claims;
using Cadence.Application.DTOs;
using Cadence.Application.Features.Sprints;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cadence.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SprintsController(IMediator mediator) : ControllerBase
{
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<List<SprintDto>>> GetAll(CancellationToken ct) =>
        Ok(await mediator.Send(new GetSprintsQuery(UserId), ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SprintDto>> GetById(Guid id, CancellationToken ct)
    {
        var sprint = await mediator.Send(new GetSprintByIdQuery(id, UserId), ct);
        return sprint is null ? NotFound() : Ok(sprint);
    }

    [HttpPost]
    public async Task<ActionResult<SprintDto>> Create([FromBody] CreateSprintRequest req, CancellationToken ct)
    {
        var sprint = await mediator.Send(new CreateSprintCommand(req.Name, req.StartDate, req.EndDate, req.Description, req.IsCurrent, UserId), ct);
        return CreatedAtAction(nameof(GetById), new { id = sprint.Id }, sprint);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<SprintDto>> Update(Guid id, [FromBody] UpdateSprintRequest req, CancellationToken ct)
    {
        try
        {
            var sprint = await mediator.Send(new UpdateSprintCommand(id, req.Name, req.StartDate, req.EndDate, req.Description, req.IsCurrent, UserId), ct);
            return Ok(sprint);
        }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        try
        {
            await mediator.Send(new DeleteSprintCommand(id, UserId), ct);
            return NoContent();
        }
        catch (KeyNotFoundException) { return NotFound(); }
    }
}
