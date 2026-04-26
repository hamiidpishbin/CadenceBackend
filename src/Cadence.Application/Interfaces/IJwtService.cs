using Cadence.Domain.Entities;

namespace Cadence.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
}
