using api.src.Auth.RefreshTokens.dtos;
using domain.src.Entities;

namespace api.src.Auth.RefreshTokens.Services;

public interface IRefreshTokenService
{
    string GenerateToken();

    string HashToken(string token);

    RefreshTokenIssueResult Create(User user, Guid? tokenFamilyId = null);
}