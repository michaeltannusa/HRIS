using HRIS.Application.Dtos.Auth;
using HRIS.Application.Dtos.Common;
using HRIS.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRIS.Api.Controllers
{
    [AllowAnonymous]
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            this._authService = authService;
        }

        [HttpPost("sign-in")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request, CancellationToken cancellationToken)
        {
            if (request is null)
                return BadRequest("request is null");

            var response = await _authService.Login(request, cancellationToken);
            if (response is null)
                return BadRequest("response is null");

            return Ok(ApiResponse<LoginResponseDto>.Ok(response));
        }
    }
}
