
using System.Security.Claims;

namespace api.src.Features.Users.Services;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor)
    : ICurrentUserService
{
    public Guid? UserId
    {
        get
        {
            var user = httpContextAccessor.HttpContext?.User;

            if (user is null || user.Identity?.IsAuthenticated != true)
                return null;

            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                         ?? user.FindFirst("sub")?.Value;

            return Guid.TryParse(userId, out var id) ? id : null;
        }
    }
}
