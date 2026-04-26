using System.Security.Claims;
using Cadence.Application.DTOs;
using Cadence.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cadence.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController(IApplicationDbContext db) : ControllerBase
{
    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> Me(CancellationToken ct)
    {
        var id = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);
        if (user is null) return NotFound();
        return Ok(new UserDto(user.Id, user.Name, user.Email, user.Role, user.Team));
    }
}
