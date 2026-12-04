using FluentValidation;

namespace AlincaSoftApi.Validators;

public static class ValidationRules
{
    public const long MaxImageBytes = 2 * 1024 * 1024;
    public static readonly string[] ImageExtensions = [".jpg", ".jpeg", ".png", ".gif", ".webp"];

    public static IRuleBuilderOptions<T, string> RequiredText<T>(this IRuleBuilder<T, string> rule, int maxLength) =>
        rule.NotEmpty().WithMessage("Bu sahə boş ola bilməz.")
            .MaximumLength(maxLength).WithMessage($"Maksimum {maxLength} simvol ola bilər.");

    public static IRuleBuilderOptions<T, string> ValidEmail<T>(this IRuleBuilder<T, string> rule) =>
        rule.RequiredText(256)
            .Matches(@"^[^\s@]+@[^\s@]+\.[^\s@]{2,}$").WithMessage("E-poçt ünvanı düzgün deyil.");

    public static IRuleBuilderOptions<T, string?> ValidPhone<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(phone => System.Text.RegularExpressions.Regex.IsMatch(NormalizePhone(phone) ?? "", @"^\+?[0-9]{9,15}$"))
            .WithMessage("Telefon nömrəsi düzgün deyil.");

    public static string? NormalizePhone(string? phone) =>
        string.IsNullOrWhiteSpace(phone) ? null : System.Text.RegularExpressions.Regex.Replace(phone, @"[\s()\-]", "");

    public static IRuleBuilderOptions<T, string?> OptionalUrl<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(url => string.IsNullOrWhiteSpace(url) ||
                         (url.Length <= 500 && Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri) &&
                          (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)))
            .WithMessage("Link http:// və ya https:// ilə başlayan düzgün ünvan olmalıdır.");

    public static IRuleBuilderOptions<T, IFormFile?> ValidImage<T>(this IRuleBuilder<T, IFormFile?> rule) =>
        rule.Must(file => file is null || (file.Length > 0 && file.Length <= MaxImageBytes &&
                                           ImageExtensions.Contains(Path.GetExtension(file.FileName).ToLowerInvariant())))
            .WithMessage("Şəkil .jpg, .jpeg, .png, .gif və ya .webp formatında və 2MB-dan kiçik olmalıdır.");

    public static IRuleBuilderOptions<T, LocalizedText> RequiredLocalized<T>(this IRuleBuilder<T, LocalizedText> rule, int maxLength) =>
        rule.NotNull().WithMessage("Bu sahə boş ola bilməz.")
            .Must(text => text is not null && !string.IsNullOrWhiteSpace(text.Az)).WithMessage("Azərbaycan dilində mətn mütləqdir.")
            .Must(text => text is null || new[] { text.Az, text.En, text.Ru }.All(value => value is not null && value.Length <= maxLength))
            .WithMessage($"Hər dil üçün maksimum {maxLength} simvol ola bilər (boş dil üçün boş mətn göndərin).");

    public static IRuleBuilderOptions<T, LocalizedText> OptionalLocalized<T>(this IRuleBuilder<T, LocalizedText> rule, int maxLength) =>
        rule.Must(text => text is not null && new[] { text.Az, text.En, text.Ru }.All(value => value is not null && value.Length <= maxLength))
            .WithMessage($"Hər dil üçün maksimum {maxLength} simvol ola bilər.");

    public static IRuleBuilderOptions<T, LocalizedList> ValidList<T>(this IRuleBuilder<T, LocalizedList> rule) =>
        rule.Must(list => list is not null && new[] { list.Az, list.En, list.Ru }.All(IsValidList))
            .WithMessage("Siyahıda maksimum 20 element olmalı, hər biri boş olmamalı və 200 simvolu keçməməlidir.");

    public static bool IsValidList(List<string>? list) =>
        list is not null && list.Count <= 20 && list.All(item => !string.IsNullOrWhiteSpace(item) && item.Length <= 200);
}
