using System.Security.Claims;

namespace AlincaSoftApi.Abstractions;

public interface ICurrentUserService
{
    bool IsAuthenticated { get; }
    string? UserId { get; }
    string? Email { get; }
    string? FullName { get; }
    string? Role { get; }
    ClaimsPrincipal Principal { get; }
}
