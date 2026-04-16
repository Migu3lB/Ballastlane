using Ballastlane.Domain.Entities;

namespace Ballastlane.Application.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
    DateTime GetExpiration();
}
