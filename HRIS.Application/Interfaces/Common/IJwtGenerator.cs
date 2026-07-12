using HRIS.Application.Dtos.Auth;

namespace HRIS.Application.Interfaces.Common
{
    public interface IJwtGenerator
    {
        string GenerateAccessToken(SessionUser user);
        string GenerateRefreshToken();
    }
}
