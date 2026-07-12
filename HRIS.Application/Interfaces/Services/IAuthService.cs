using HRIS.Application.Dtos.Auth;

namespace HRIS.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<LoginResponseDto> Login(LoginRequest request, CancellationToken cancellationToken);
    }
}
