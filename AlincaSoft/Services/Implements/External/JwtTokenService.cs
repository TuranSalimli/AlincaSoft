using AlincaSoftApi.Entities;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace AlincaSoftApi.Services.Implements.External;

public class JwtTokenService(IConfiguration configuration)
{
    public (string Token, DateTime ExpiresAt) CreateAccessToken(User user)
    {
        var expiresAt = DateTime.UtcNow.AddMinutes(configuration.GetValue<int?>("Jwt:AccessTokenMinutes") ?? 15);
        var secretKey = configuration["Jwt:SecretKey"]!;
        var now = DateTimeOffset.UtcNow;
        var payload = new Dictionary<string, object>
        {
            ["iss"] = configuration["Jwt:Issuer"]!,
            ["aud"] = configuration["Jwt:Audience"]!,
            ["nbf"] = now.ToUnixTimeSeconds(),
            ["exp"] = new DateTimeOffset(expiresAt).ToUnixTimeSeconds(),
            ["sub"] = user.Id.ToString(),
            ["unique_name"] = user.UserName,
            ["email"] = user.Email,
            ["role"] = ((int)user.Role).ToString(),
            ["FullName"] = user.FullName
        };
        var header = Base64UrlEncode(Encoding.UTF8.GetBytes("{\"alg\":\"HS256\",\"typ\":\"JWT\"}"));
        var body = Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(payload));
        var unsignedToken = $"{header}.{body}";
        var signature = Sign(unsignedToken, secretKey);
        return ($"{unsignedToken}.{signature}", expiresAt);
    }

    public string CreateRefreshToken() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

    public bool TryValidateAccessToken(string token, out ClaimsPrincipal? principal)
    {
        principal = null;
        var parts = token.Split('.');
        if (parts.Length != 3 || !VerifySignature($"{parts[0]}.{parts[1]}", parts[2]))
            return false;

        try
        {
            using var document = JsonDocument.Parse(Base64UrlDecode(parts[1]));
            var payload = document.RootElement;
            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if (GetString(payload, "iss") != configuration["Jwt:Issuer"] ||
                GetString(payload, "aud") != configuration["Jwt:Audience"] ||
                !payload.TryGetProperty("nbf", out var notBefore) || notBefore.GetInt64() > now ||
                !payload.TryGetProperty("exp", out var expires) || expires.GetInt64() <= now)
                return false;

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, GetString(payload, "sub")),
                new Claim(ClaimTypes.Name, GetString(payload, "unique_name")),
                new Claim(ClaimTypes.Email, GetString(payload, "email")),
                new Claim(ClaimTypes.Role, GetString(payload, "role")),
                new Claim("FullName", GetString(payload, "FullName"))
            };
            principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "Bearer", ClaimTypes.Name, ClaimTypes.Role));
            return true;
        }
        catch (ArgumentException) { return false; }
        catch (FormatException) { return false; }
        catch (JsonException) { return false; }
        catch (InvalidOperationException) { return false; }
    }

    private bool VerifySignature(string unsignedToken, string signature)
    {
        var expected = Base64UrlDecode(Sign(unsignedToken, configuration["Jwt:SecretKey"]!));
        var actual = Base64UrlDecode(signature);
        return CryptographicOperations.FixedTimeEquals(expected, actual);
    }

    private static string GetString(JsonElement payload, string name) =>
        payload.TryGetProperty(name, out var value) ? value.GetString() ?? throw new FormatException() : throw new FormatException();

    private static string Sign(string value, string key)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key));
        return Base64UrlEncode(hmac.ComputeHash(Encoding.UTF8.GetBytes(value)));
    }

    private static string Base64UrlEncode(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    private static byte[] Base64UrlDecode(string value)
    {
        var base64 = value.Replace('-', '+').Replace('_', '/');
        return Convert.FromBase64String(base64.PadRight(base64.Length + (4 - base64.Length % 4) % 4, '='));
    }
}
