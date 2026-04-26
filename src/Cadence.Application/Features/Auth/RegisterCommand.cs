using Cadence.Application.DTOs;
using Cadence.Application.Interfaces;
using Cadence.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cadence.Application.Features.Auth;

public record RegisterCommand(string Name, string Email, string Password, string Role, string Team) : IRequest<AuthResponseDto>;

public class RegisterCommandHandler(IApplicationDbContext db, IJwtService jwt, IPasswordHasher hasher) : IRequestHandler<RegisterCommand, AuthResponseDto>
{
    public async Task<AuthResponseDto> Handle(RegisterCommand request, CancellationToken ct)
    {
        if (await db.Users.AnyAsync(u => u.Email == request.Email, ct))
            throw new InvalidOperationException("Email already registered.");

        var user = new User
        {
            Name = request.Name,
            Email = request.Email,
            PasswordHash = hasher.Hash(request.Password),
            Role = request.Role,
            Team = request.Team
        };

        db.Users.Add(user);
        await db.SaveChangesAsync(ct);

        return new AuthResponseDto(jwt.GenerateToken(user), new UserDto(user.Id, user.Name, user.Email, user.Role, user.Team));
    }
}
