using CS_PROJ_TEST_NEW.Models.Entities;

namespace CS_PROJ_TEST_NEW.Services.Auth
{
    public interface ITokenService
    {
        (string token, DateTime expiresAtUtc) CreateAccessToken(User user);
    }
}
