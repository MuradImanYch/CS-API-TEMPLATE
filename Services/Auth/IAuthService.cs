using CS_PROJ_TEST_NEW.Models.DTOs.Auth;

namespace CS_PROJ_TEST_NEW.Services.Auth
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto, CancellationToken ct = default);
        Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken ct = default);
    }
}
