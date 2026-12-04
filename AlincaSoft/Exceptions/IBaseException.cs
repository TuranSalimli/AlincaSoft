namespace AlincaSoftApi.Exceptions;

/// <summary>An error whose message is safe to show to API clients.</summary>
public interface IBaseException
{
    int StatusCode { get; set; }
}

public class NotFoundException(string message) : Exception(message), IBaseException
{
    public int StatusCode { get; set; } = StatusCodes.Status404NotFound;
}

public class AlreadyExistsException(string message) : Exception(message), IBaseException
{
    public int StatusCode { get; set; } = StatusCodes.Status409Conflict;
}

public class ConflictException(string message) : Exception(message), IBaseException
{
    public int StatusCode { get; set; } = StatusCodes.Status409Conflict;
}

public class BadRequestException(string message) : Exception(message), IBaseException
{
    public int StatusCode { get; set; } = StatusCodes.Status400BadRequest;
}

public class InvalidUserCredentialsException(string message = "İstifadəçi adı/e-poçt və ya şifrə yanlışdır.")
    : Exception(message), IBaseException
{
    public int StatusCode { get; set; } = StatusCodes.Status401Unauthorized;
}

public class UserIsDeactivatedException() : Exception("Hesabınız deaktiv edilib."), IBaseException
{
    public int StatusCode { get; set; } = StatusCodes.Status403Forbidden;
}
