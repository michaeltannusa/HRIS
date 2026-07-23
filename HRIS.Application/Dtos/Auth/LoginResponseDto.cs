namespace HRIS.Application.Dtos.Auth
{
    public class LoginResponseDto
    {
        public SessionUser User { get; set; } = new();
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }
}
