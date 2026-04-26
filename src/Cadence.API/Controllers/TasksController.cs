using System.Security.Claims;
using Cadence.Application.DTOs;
using Cadence.Application.Features.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cadence.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController(IMediator mediator) : ControllerBase
{
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<List<TaskDto>>> GetBySprint([FromQuery] Guid sprintId, CancellationToken ct) =>
        Ok(await mediator.Send(new GetTasksBySprintQuery(sprintId, UserId), ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TaskDto>> GetById(Guid id, CancellationToken ct)
    {
        var task = await mediator.Send(new GetTaskByIdQuery(id, UserId), ct);
        return task is null ? NotFound() : Ok(task);
    }

    [HttpPost]
    public async Task<ActionResult<TaskDto>> Create([FromBody] CreateTaskRequest req, CancellationToken ct)
    {
        try
        {
            var task = await mediator.Send(new CreateTaskCommand(req.Title, req.Type, req.Priority, req.SprintId, req.AssigneeId, req.Notes, UserId), ct);
            return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
        }
        catch (KeyNotFoundException) { return NotFound("Sprint not found."); }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TaskDto>> Update(Guid id, [FromBody] UpdateTaskRequest req, CancellationToken ct)
    {
        try
        {
            var task = await mediator.Send(new UpdateTaskCommand(id, req.Title, req.Type, req.Status, req.Priority, req.Notes, req.AssigneeId, UserId), ct);
            return Ok(task);
        }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        try
        {
            await mediator.Send(new DeleteTaskCommand(id, UserId), ct);
            return NoContent();
        }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost("{id:guid}/todos")]
    public async Task<ActionResult<TodoItemDto>> AddTodo(Guid id, [FromBody] CreateTodoRequest req, CancellationToken ct)
    {
        try
        {
            var todo = await mediator.Send(new AddTodoCommand(id, req.Text, UserId), ct);
            return Ok(todo);
        }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPut("{id:guid}/todos/{todoId:guid}")]
    public async Task<ActionResult<TodoItemDto>> UpdateTodo(Guid id, Guid todoId, [FromBody] UpdateTodoRequest req, CancellationToken ct)
    {
        try
        {
            var todo = await mediator.Send(new UpdateTodoCommand(id, todoId, req.Text, req.IsDone, UserId), ct);
            return Ok(todo);
        }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpDelete("{id:guid}/todos/{todoId:guid}")]
    public async Task<IActionResult> DeleteTodo(Guid id, Guid todoId, CancellationToken ct)
    {
        try
        {
            await mediator.Send(new DeleteTodoCommand(id, todoId, UserId), ct);
            return NoContent();
        }
        catch (KeyNotFoundException) { return NotFound(); }
    }
}
