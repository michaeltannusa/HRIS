using HRIS.Application.Dtos.Auth;
using HRIS.Application.Interfaces.Common;
using HRIS.Application.Interfaces.Services;
using HRIS.Domain.Entities;
using Mapster;
using MapsterMapper;

namespace HRIS.Application.Services
{
    internal class AuthService : IAuthService
    {
        private readonly IHrisUow _hrisUow;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtGenerator _jwtGenerator;

        public AuthService(IHrisUow hrisUow, IPasswordHasher passwordHasher, IJwtGenerator jwtGenerator)
        {
            this._hrisUow = hrisUow;
            this._passwordHasher = passwordHasher;
            this._jwtGenerator = jwtGenerator;
        }

        public async Task<LoginResponseDto> Login(LoginRequest request, CancellationToken cancellationToken)
        {        
            if (string.IsNullOrWhiteSpace(request.Username))
                throw new Exception("Empty username");

            if (string.IsNullOrWhiteSpace(request.Password))
                throw new Exception("Empty password");

            var user = await _hrisUow.UserRepo.GetByUsername(request.Username, cancellationToken);
            if (user is null)
                throw new Exception($"{request.Username} not found");

            var isCorrectPassword = _passwordHasher.Verify(request.Password, user.PasswordHash);
            if (!isCorrectPassword)
                throw new Exception("Password salah");

            SessionUser sessionUser = user.Adapt<SessionUser>();
            if (sessionUser is null)
                throw new Exception("Session user null");

            var accessToken = _jwtGenerator.GenerateAccessToken(sessionUser);
            var refreshToken = _jwtGenerator.GenerateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);

            await _hrisUow.SaveChangesAsync();

            return new LoginResponseDto
            {
                User = sessionUser,
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }
    }
}
