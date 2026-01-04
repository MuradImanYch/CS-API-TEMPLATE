using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CS_PROJ_TEST_NEW.Models.Entities;

namespace CS_PROJ_TEST_NEW.Services.Auth
{
    public class TokenService : ITokenService
    {
        private readonly string _secret;
        private readonly string? _issuer;
        private readonly string? _audience;
        private readonly int _expiresMin;

        public TokenService(IConfiguration cfg)
        {
            _secret = cfg["JWT_SECRET"] ?? throw new Exception("JWT_SECRET is missing");
            _issuer = cfg["JWT_ISSUER"];
            _audience = cfg["JWT_AUDIENCE"];
            _expiresMin = int.TryParse(cfg["JWT_EXPIRES_MIN"], out var m) ? m : 60;
        }

        public (string token, DateTime expiresAtUtc) CreateAccessToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expires = DateTime.UtcNow.AddMinutes(_expiresMin);

            var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.ID.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.USERNAME),
            new Claim(ClaimTypes.NameIdentifier, user.ID.ToString()),
            new Claim(ClaimTypes.Name, user.USERNAME),
        };

            var jwt = new JwtSecurityToken(
                issuer: string.IsNullOrWhiteSpace(_issuer) ? null : _issuer,
                audience: string.IsNullOrWhiteSpace(_audience) ? null : _audience,
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );

            var token = new JwtSecurityTokenHandler().WriteToken(jwt);
            return (token, expires);
        }

    }
}
