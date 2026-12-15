using FluentValidation;

namespace AlincaSoftApi.Validators;

public class ProjectPostDTOValidator : AbstractValidator<ProjectPostDTO>
{
    public const int MaxGalleryImages = 10;

    public ProjectPostDTOValidator()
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
        RuleFor(x => x.Image).NotNull().WithMessage("Əsas şəkil mütləq əlavə edilməlidir.").ValidImage();
        RuleFor(x => x.Images).Must(images => images is null || images.Count <= MaxGalleryImages)
            .WithMessage($"Maksimum {MaxGalleryImages} əlavə şəkil yükləmək olar.");
        RuleForEach(x => x.Images).ValidImage();
    }
}
