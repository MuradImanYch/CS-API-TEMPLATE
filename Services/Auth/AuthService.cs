using CS_PROJ_TEST_NEW.Data;
using CS_PROJ_TEST_NEW.Models.DTOs.Auth;
using CS_PROJ_TEST_NEW.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


namespace CS_PROJ_TEST_NEW.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;
        private readonly ITokenService _tokenService;
        private readonly PasswordHasher<User> _hasher = new();

        public AuthService(AppDbContext db, ITokenService tokenService)
        {
            _db = db;
            _tokenService = tokenService;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto, CancellationToken ct = default)
        {
            var username = dto.Username.Trim();

            var exists = await _db.Users.AnyAsync(x => x.USERNAME == username, ct);
            if (exists) throw new Exception("Username already exists");

            var user = new User
            {
                USERNAME = username
            };

            user.PASSWORD = _hasher.HashPassword(user, dto.Password);

            _db.Users.Add(user);
            await _db.SaveChangesAsync(ct);

            var (token, exp) = _tokenService.CreateAccessToken(user);
            return new AuthResponseDto { AccessToken = token, ExpiresAtUtc = exp };
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken ct = default)
        {
            var username = dto.Username.Trim();

            var user = await _db.Users.FirstOrDefaultAsync(x => x.USERNAME == username, ct);
            if (user is null) throw new Exception("Invalid username or password");

            var verify = _hasher.VerifyHashedPassword(user, user.PASSWORD, dto.Password);
            if (verify == PasswordVerificationResult.Failed)
                throw new Exception("Invalid username or password");

            var (token, exp) = _tokenService.CreateAccessToken(user);
            return new AuthResponseDto { AccessToken = token, ExpiresAtUtc = exp };
        }
    }
}
