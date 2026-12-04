namespace AlincaSoftApi.Abstractions;

public interface IAccountService
{
    Task<Response<Guid>> SignUpAsync(SignUpDTO signUpDTO);
    Task<Response<SignInResponseDTO>> SignInAsync(SignInDTO signInDTO);
    Task<Response<SignInResponseDTO>> SignInWithRefreshTokenAsync(string refreshToken);
    Task<Response<NoContent>> LogoutAsync(string refreshToken);
    Task<Response<NoContent>> ChangePasswordAsync(ChangePasswordDTO changePasswordDTO);
    Task<Response<UserGetDTO>> GetMyInformationAsync(CancellationToken cancellationToken = default);
}
