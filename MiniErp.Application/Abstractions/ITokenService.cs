using MiniErp.Domain.Entities;

namespace MiniErp.Application.Abstractions;

public interface ITokenService
{
    string GenerateToken(AppUser user);
}
