using FluentValidation;

namespace AlincaSoftApi.Validators;

public class AboutPostDTOValidator : AbstractValidator<AboutPostDTO>
{
    public AboutPostDTOValidator()
    {
        RuleFor(x => x.Title).RequiredText(250);
        RuleFor(x => x.Subtitle).RequiredText(2000);
        RuleFor(x => x.Image).ValidImage();
        RuleFor(x => x.ImageAlt).OptionalLocalized(SeoRules.MaxAlt);
    }
}

public class AboutPutDTOValidator : AbstractValidator<AboutPutDTO>
{
    public AboutPutDTOValidator()
    {
        RuleFor(x => x.Title).RequiredText(250);
        RuleFor(x => x.Subtitle).RequiredText(2000);
        RuleFor(x => x.Image).ValidImage();
        RuleFor(x => x.ImageAlt).OptionalLocalized(SeoRules.MaxAlt);
    }
}
