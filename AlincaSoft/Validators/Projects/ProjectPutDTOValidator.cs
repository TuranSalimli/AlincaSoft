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
        RuleFor(x => x.Image).ValidImage();
        RuleForEach(x => x.Images).ValidImage();
    }
}
