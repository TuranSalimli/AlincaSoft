namespace AlincaSoftApi.DTOs;

public class EmailSendDTO
{
    public string Subject { get; set; } = null!;
    public string Body { get; set; } = null!;
    public string PlainTextBody { get; set; } = null!;
    public string? ReplyTo { get; set; }
}
