using AlincaSoftApi.Authorization;
using FluentValidation;

namespace AlincaSoftApi.Validators;

internal static class PasswordRules
{
    public static IRuleBuilderOptions<T, string> StrongPassword<T>(this IRuleBuilder<T, string> rule) =>
        rule.RequiredText(128).MinimumLength(8).WithMessage("Şifrə ən azı 8 simvol olmalıdır.");
}

public class SignUpDTOValidator : AbstractValidator<SignUpDTO>
{
    public SignUpDTOValidator()
    {
        RuleFor(x => x.UserName).RequiredText(100).MinimumLength(3)
            .Matches("^[A-Za-z0-9._-]+$").WithMessage("İstifadəçi adında yalnız hərf, rəqəm, nöqtə, tire və alt xətt ola bilər.");
        RuleFor(x => x.FullName).RequiredText(200);
        RuleFor(x => x.Email).ValidEmail();
        RuleFor(x => x.Password).StrongPassword();
        RuleFor(x => x.Role).IsInEnum().WithMessage("Rol düzgün deyil.");
    }
}

public class SignInDTOValidator : AbstractValidator<SignInDTO>
{
    public SignInDTOValidator()
    {
        RuleFor(x => x.UserNameOrEmail).RequiredText(256);
        RuleFor(x => x.Password).RequiredText(128);
    }
}

public class RefreshTokenDTOValidator : AbstractValidator<RefreshTokenDTO>
{
    public RefreshTokenDTOValidator() => RuleFor(x => x.RefreshToken).RequiredText(500);
}

public class ChangePasswordDTOValidator : AbstractValidator<ChangePasswordDTO>
{
    public ChangePasswordDTOValidator()
    {
        RuleFor(x => x.CurrentPassword).RequiredText(128);
        RuleFor(x => x.NewPassword).StrongPassword()
            .NotEqual(x => x.CurrentPassword).WithMessage("Yeni şifrə köhnəsindən fərqli olmalıdır.");
    }
}

public class UserPutDTOValidator : AbstractValidator<UserPutDTO>
{
    public UserPutDTOValidator()
    {
        RuleFor(x => x.FullName).RequiredText(200);
        RuleFor(x => x.Role).IsInEnum().WithMessage("Rol düzgün deyil.");
    }
}

public class UserPermissionsPutDTOValidator : AbstractValidator<UserPermissionsPutDTO>
{
    public UserPermissionsPutDTOValidator() =>
        RuleForEach(x => x.Permissions)
            .Must(permission => Permissions.All.Contains(permission))
            .WithMessage("Naməlum icazə: {PropertyValue}");
}
