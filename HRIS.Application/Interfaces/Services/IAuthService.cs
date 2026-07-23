using HRIS.Application.Dtos.Auth;

namespace HRIS.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<LoginResponseDto> Login(LoginRequestDto request, CancellationToken cancellationToken);
    }
}
