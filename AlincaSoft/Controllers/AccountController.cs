using AlincaSoftApi.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AlincaSoftApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AccountController(IAccountService accountService) : ControllerBase
{
    #region SignUp
    [HttpPost("sign-up")]
    [Authorize(Policy = Policies.AdminOnly)]
    public async Task<IActionResult> SignUp(SignUpDTO signUpDTO)
    {
        var response = await accountService.SignUpAsync(signUpDTO);
        return StatusCode(response.StatusCode, response);
    }
    #endregion

    #region SignIn
    [HttpPost("sign-in")]
    [EnableRateLimiting(RateLimitPolicies.Auth)]
    public async Task<IActionResult> SignIn(SignInDTO signInDTO)
    {
        var response = await accountService.SignInAsync(signInDTO);
        return Ok(response);
    }

    [HttpPost("refresh-token")]
    [EnableRateLimiting(RateLimitPolicies.Auth)]
    public async Task<IActionResult> RefreshToken(RefreshTokenDTO refreshTokenDTO)
    {
        var response = await accountService.SignInWithRefreshTokenAsync(refreshTokenDTO.RefreshToken);
        return Ok(response);
    }
    #endregion

    #region Logout
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(RefreshTokenDTO refreshTokenDTO)
    {
        var response = await accountService.LogoutAsync(refreshTokenDTO.RefreshToken);
        return Ok(response);
    }
    #endregion

    #region ChangePassword
    [Authorize]
    [HttpPost("change-password")]
    [EnableRateLimiting(RateLimitPolicies.Auth)]
    public async Task<IActionResult> ChangePassword(ChangePasswordDTO changePasswordDTO)
    {
        var response = await accountService.ChangePasswordAsync(changePasswordDTO);
        return Ok(response);
    }
    #endregion

    #region MyInformation
    [Authorize]
    [HttpGet("my-information")]
    public async Task<IActionResult> MyInformation(CancellationToken cancellationToken = default)
    {
        var response = await accountService.GetMyInformationAsync(cancellationToken);
        return Ok(response);
    }
    #endregion
}
