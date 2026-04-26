using Cadence.Application.DTOs;
using Cadence.Application.Features.Auth;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Cadence.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IMediator mediator) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterRequest req, CancellationToken ct)
    {
        try
        {
            var result = await mediator.Send(new RegisterCommand(req.Name, req.Email, req.Password, req.Role, req.Team), ct);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginRequest req, CancellationToken ct)
    {
        try
        {
            var result = await mediator.Send(new LoginCommand(req.Email, req.Password), ct);
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }
}
