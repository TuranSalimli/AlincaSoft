namespace AlincaSoftApi.Common;

/// <summary>Bound from the "MailKitOptions" configuration section.</summary>
public class MailKitOptions
{
    public const string Section = "MailKitOptions";

    public string Mail { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public List<string> ReceiverEmails { get; set; } = [];
}
