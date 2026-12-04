using System.Security.Claims;
using AlincaSoftApi.Authorization;

namespace AlincaSoftApi.Concretes.InternalService;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public bool IsAuthenticated => Principal.Identity?.IsAuthenticated == true;

    public string? UserId => Find(UserClaims.Id);
    public string? Email => Find(UserClaims.Email);
    public string? FullName => Find(UserClaims.FullName);
    public string? Role => Find(UserClaims.Role);

    public ClaimsPrincipal Principal =>
        httpContextAccessor.HttpContext?.User ?? new ClaimsPrincipal(new ClaimsIdentity());

    private string? Find(string type) => Principal.FindFirst(type)?.Value;
}
