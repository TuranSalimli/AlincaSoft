using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text.Encodings.Web;

namespace AlincaSoftApi.Services.Implements.External.Authentication;

public class JwtAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    JwtTokenService tokenService)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("Authorization", out var header) ||
            !AuthenticationHeaderValue.TryParse(header, out var authorization) ||
            !string.Equals(authorization.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase) ||
            string.IsNullOrWhiteSpace(authorization.Parameter))
            return Task.FromResult(AuthenticateResult.NoResult());

        if (!tokenService.TryValidateAccessToken(authorization.Parameter, out var principal))
            return Task.FromResult(AuthenticateResult.Fail("Invalid or expired access token."));

        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(principal!, Scheme.Name)));
    }
}
