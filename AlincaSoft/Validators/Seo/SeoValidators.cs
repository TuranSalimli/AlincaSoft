using FluentValidation;

namespace AlincaSoftApi.Validators;

public class SeoSettingsPutDTOValidator : AbstractValidator<SeoSettingsPutDTO>
{
    public SeoSettingsPutDTOValidator()
    {
        RuleFor(x => x.SiteName).RequiredText(100);
        RuleFor(x => x.SiteUrl).RequiredText(200)
            .Must(BeSiteOrigin).WithMessage("Sayt ünvanı https://alincasoft.az kimi, yolsuz olmalıdır.");
        RuleFor(x => x.DefaultTitle).RequiredLocalized(SeoRules.MaxTitle);
        RuleFor(x => x.DefaultDescription).RequiredLocalized(SeoRules.MaxDescription);
        RuleFor(x => x.OgImageAlt).OptionalLocalized(SeoRules.MaxAlt);
        RuleFor(x => x.OgImage).ValidImage();
        RuleFor(x => x.Favicon).ValidImage();
        RuleFor(x => x.Logo).ValidImage();
    }

    /// <summary>Only the origin: scheme and host (no path, query or fragment).</summary>
    public static bool BeSiteOrigin(string? value) =>
        Uri.TryCreate(value?.Trim(), UriKind.Absolute, out var uri) &&
        (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps) &&
        uri.AbsolutePath == "/" && string.IsNullOrEmpty(uri.Query) && string.IsNullOrEmpty(uri.Fragment) &&
        string.IsNullOrEmpty(uri.UserInfo);
}

public class PageSeoPutDTOValidator : AbstractValidator<PageSeoPutDTO>
{
    public PageSeoPutDTOValidator() => this.MetaRules(x => x.MetaTitle, x => x.MetaDescription);
}
