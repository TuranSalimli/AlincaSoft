using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace AlincaSoftApi.Concretes.ExternalService;

public class EmailService(IOptions<MailKitOptions> options, ILogger<EmailService> logger) : IEmailService
{
    // The visitor waits for this call, so a slow mail server must not block the request for long.
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(15);

    private readonly MailKitOptions _options = options.Value;

    public async Task NotifyAsync(EmailSendDTO emailSendDTO)
    {
        var receivers = _options.ReceiverEmails.Where(e => !string.IsNullOrWhiteSpace(e)).ToList();
        if (string.IsNullOrWhiteSpace(_options.Host) || string.IsNullOrWhiteSpace(_options.Mail) || receivers.Count == 0)
        {
            logger.LogWarning("Email was not sent: the {Section} configuration is incomplete.", MailKitOptions.Section);
            return;
        }

        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("AlincaSoft", _options.Mail));

            foreach (var receiver in receivers)
                message.To.Add(MailboxAddress.Parse(receiver.Trim()));

            if (MailboxAddress.TryParse(emailSendDTO.ReplyTo, out var replyTo))
                message.ReplyTo.Add(replyTo);

            message.Subject = emailSendDTO.Subject;
            message.Body = new BodyBuilder
            {
                HtmlBody = emailSendDTO.Body,
                TextBody = emailSendDTO.PlainTextBody
            }.ToMessageBody();

            using var cancellation = new CancellationTokenSource(Timeout);
            using var smtpClient = new SmtpClient();
            await smtpClient.ConnectAsync(_options.Host, _options.Port, SecureSocketOptions.Auto, cancellation.Token);
            await smtpClient.AuthenticateAsync(_options.Mail, _options.Password, cancellation.Token);
            await smtpClient.SendAsync(message, cancellation.Token);
            await smtpClient.DisconnectAsync(true, cancellation.Token);
        }
        catch (Exception exception)
        {
            // The message is already stored in the database; the visitor must not see a mail server error.
            logger.LogError(exception, "Email could not be sent: {Subject}", emailSendDTO.Subject);
        }
    }
}
