using FluentValidation;

namespace AlincaSoftApi.Middlewares;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);

            if (!context.Response.HasStarted)
            {
                if (context.Response.StatusCode == StatusCodes.Status401Unauthorized)
                    await WriteAsync(context, 401, "Sistemə giriş tələb olunur.", ["Sistemə giriş tələb olunur."]);
                else if (context.Response.StatusCode == StatusCodes.Status403Forbidden)
                    await WriteAsync(context, 403, "Forbidden", ["Bu əməliyyat üçün icazəniz yoxdur."]);
            }
        }
        // The client closed the connection: nothing to answer and not a server error.
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
        }
        catch (Exception ex) when (!context.Response.HasStarted)
        {
            var (statusCode, message, errors) = ex switch
            {
                ValidationException validationEx =>
                    (400, "Validation failed", validationEx.Errors.Select(e => e.ErrorMessage).Distinct().ToList()),
                IBaseException baseEx => (baseEx.StatusCode, ex.Message, [ex.Message]),
                DbUpdateException => (409, "Conflict", ["Məlumat bazadakı mövcud qeydlərlə ziddiyyət təşkil edir."]),
                BadHttpRequestException bad => (bad.StatusCode, "Bad request", ["Sorğu düzgün deyil."]),
                // Internal details are logged, never sent to the client.
                _ => (500, "Something went wrong", new List<string> { "Serverdə xəta baş verdi." })
            };

            if (ex is not (ValidationException or IBaseException))
                logger.LogError(ex, "Unhandled exception while processing {Method} {Path}",
                    context.Request.Method, context.Request.Path);

            await WriteAsync(context, statusCode, message, errors);
        }
    }

    private static Task WriteAsync(HttpContext context, int statusCode, string message, List<string> errors)
    {
        context.Response.StatusCode = statusCode;
        return context.Response.WriteAsJsonAsync(Response<NoContent>.GetFailureResponse(message, errors, statusCode));
    }
}
