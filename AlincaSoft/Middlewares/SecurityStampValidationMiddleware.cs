using AlincaSoftApi.Authorization;

namespace AlincaSoftApi.Middlewares;

/// <summary>Rejects tokens of removed users and tokens issued before the security stamp changed.</summary>
public class SecurityStampValidationMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, AlincaSoftDbContext dbContext)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var securityStamp = context.User.FindFirst(UserClaims.SecurityStamp)?.Value;

            if (!Guid.TryParse(context.User.FindFirst(UserClaims.Id)?.Value, out var userId) ||
                string.IsNullOrEmpty(securityStamp) ||
                !await dbContext.Users.AnyAsync(u => u.Id == userId && u.SecurityStamp == securityStamp, context.RequestAborted))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }
        }

        await next(context);
    }
}
