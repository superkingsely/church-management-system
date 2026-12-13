
using api.src.Auth.Jwt.DTOs;
using domain.src.Entities;

namespace api.src.Auth.Jwt.Interfaces;

public interface IJwtTokenService
{
    TokenResponse GenerateAccessToken(User user);
}
