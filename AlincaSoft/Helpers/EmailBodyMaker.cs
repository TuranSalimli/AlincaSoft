using System.Net;
using System.Text;

namespace AlincaSoftApi.Helpers;

/// <summary>Builds the notification letters. Styles are inline because mail clients often drop style blocks.</summary>
public static class EmailBodyMaker
{
    private const string Dark = "#111827";
    private const string Border = "#d1d5db";

    public static EmailSendDTO GetContactMailBody(ContactUs message)
    {
        var isApplication = message.Type == MessageType.Application;
        var title = isApplication ? "Yeni müraciət" : "Yeni sual";

        var rows = new List<(string Label, string? Value)>
        {
            ("Ad və soyad", message.Name),
            ("E-poçt", message.Email),
            ("Telefon", message.PhoneNumber),
            ("Şirkət", message.Company),
            ("Xidmətlər", string.Join(", ", message.Services)),
            ("Büdcə", message.Budget),
            ("Mesaj", message.Message)
        };
        rows.RemoveAll(row => string.IsNullOrWhiteSpace(row.Value));

        var html = new StringBuilder()
            .Append("<!DOCTYPE html><html lang=\"az\"><head><meta charset=\"UTF-8\"></head>")
            .Append("<body style=\"margin:0;padding:24px;background-color:#f3f4f6;font-family:'Segoe UI',Tahoma,sans-serif;\">")
            .Append("<table role=\"presentation\" width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" style=\"max-width:640px;margin:0 auto;background-color:#ffffff;\">")
            .Append($"<tr><td style=\"background-color:{Dark};color:#ffffff;padding:20px 24px;font-size:20px;font-weight:700;\">AlincaSoft · {title}</td></tr>")
            .Append("<tr><td style=\"padding:24px;\">")
            .Append("<table role=\"presentation\" width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" style=\"border-collapse:collapse;\">");

        var plain = new StringBuilder().AppendLine($"AlincaSoft - {title}").AppendLine();

        foreach (var (label, value) in rows)
        {
            html.Append("<tr>")
                .Append($"<td width=\"32%\" valign=\"top\" style=\"border:1px solid {Border};background-color:#f9fafb;padding:10px 14px;font-weight:600;font-size:14px;\">{Encode(label)}</td>")
                .Append($"<td valign=\"top\" style=\"border:1px solid {Border};padding:10px 14px;font-size:14px;line-height:1.5;\">{Encode(value!)}</td>")
                .Append("</tr>");
            plain.AppendLine($"{label}: {value}");
        }

        html.Append("</table>")
            .Append("<p style=\"margin:16px 0 0;font-size:12px;color:#6b7280;\">Bu məktub sayt vasitəsilə avtomatik göndərilib.</p>")
            .Append("</td></tr></table></body></html>");

        return new EmailSendDTO
        {
            Subject = $"{title} - {message.Name}".ReplaceLineEndings(" "),
            Body = html.ToString(),
            PlainTextBody = plain.ToString(),
            ReplyTo = message.Email
        };
    }

    // Everything the visitor typed is encoded, so it cannot inject markup into the letter.
    private static string Encode(string value) =>
        WebUtility.HtmlEncode(value).ReplaceLineEndings("<br>");
}
