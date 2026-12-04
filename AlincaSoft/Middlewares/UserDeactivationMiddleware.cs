using AlincaSoftApi.Authorization;

namespace AlincaSoftApi.Middlewares;

public class UserDeactivationMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, AlincaSoftDbContext dbContext)
    {
        if (context.User.Identity?.IsAuthenticated == true &&
            Guid.TryParse(context.User.FindFirst(UserClaims.Id)?.Value, out var userId) &&
            await dbContext.Users.AnyAsync(u => u.Id == userId && !u.IsActive, context.RequestAborted))
        {
            throw new UserIsDeactivatedException();
        }

        await next(context);
    }
}
