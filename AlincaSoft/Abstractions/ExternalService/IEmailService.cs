namespace AlincaSoftApi.Abstractions;

public interface IEmailService
{
    /// <summary>
    /// Sends a notification to the configured receivers. Best effort: failures are logged and never thrown.
    /// </summary>
    Task NotifyAsync(EmailSendDTO emailSendDTO);
}
