using Cadence.Application.DTOs;
using Cadence.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Cadence.Application.Features.Auth;

public record LoginCommand(string Email, string Password) : IRequest<AuthResponseDto>;

public class LoginCommandHandler(IApplicationDbContext db, IJwtService jwt, IPasswordHasher hasher) : IRequestHandler<LoginCommand, AuthResponseDto>
{
    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken ct)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == request.Email, ct)
            ?? throw new UnauthorizedAccessException("Invalid credentials.");

        if (!hasher.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid credentials.");

        return new AuthResponseDto(jwt.GenerateToken(user), new UserDto(user.Id, user.Name, user.Email, user.Role, user.Team));
    }
}
