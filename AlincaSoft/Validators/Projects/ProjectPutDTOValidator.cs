using FluentValidation;

namespace AlincaSoftApi.Validators;

public class ProjectPutDTOValidator : AbstractValidator<ProjectPutDTO>
{
    public ProjectPutDTOValidator()
    {
        RuleFor(x => x.CategoryId).NotEmpty().WithMessage("Kateqoriya seçilməlidir.");
        RuleFor(x => x.Title).RequiredText(250);
        RuleFor(x => x.Subtitle).RequiredText(1024);
        RuleFor(x => x.Description).RequiredText(20_000);
        RuleFor(x => x.Link).OptionalUrl();
        RuleFor(x => x.Slug).OptionalSlug();
        this.MetaRules(x => x.MetaTitle, x => x.MetaDescription);
        RuleFor(x => x.ImageAlt).OptionalLocalized(SeoRules.MaxAlt);
        RuleForEach(x => x.ImageAlts).OptionalLocalized(SeoRules.MaxAlt);
        RuleFor(x => x.Image).ValidImage();
        RuleForEach(x => x.Images).ValidImage();
        RuleForEach(x => x.ExistingImageAlts).ChildRules(alt => alt.RuleFor(a => a.ImageAlt).OptionalLocalized(SeoRules.MaxAlt));
    }
}
