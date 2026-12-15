using FluentValidation;

namespace AlincaSoftApi.Validators;

public class PartnerPostDTOValidator : AbstractValidator<PartnerPostDTO>
{
    public PartnerPostDTOValidator()
    {
        RuleFor(x => x.Name).RequiredText(200);
        RuleFor(x => x.Website).OptionalUrl();
        RuleFor(x => x.SortOrder).InclusiveBetween(0, 10_000).WithMessage("Sıra 0-10000 arasında olmalıdır.");
        RuleFor(x => x.Logo).NotNull().WithMessage("Loqo mütləq əlavə edilməlidir.").ValidImage();
        RuleFor(x => x.LogoAlt).OptionalLocalized(SeoRules.MaxAlt);
    }
}

public class PartnerPutDTOValidator : AbstractValidator<PartnerPutDTO>
{
    public PartnerPutDTOValidator()
    {
        RuleFor(x => x.Name).RequiredText(200);
        RuleFor(x => x.Website).OptionalUrl();
        RuleFor(x => x.SortOrder).InclusiveBetween(0, 10_000).WithMessage("Sıra 0-10000 arasında olmalıdır.");
        RuleFor(x => x.Logo).ValidImage();
        RuleFor(x => x.LogoAlt).OptionalLocalized(SeoRules.MaxAlt);
    }
}
