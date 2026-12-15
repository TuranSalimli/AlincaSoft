using AlincaSoftApi.Helpers;
using FluentValidation;

namespace AlincaSoftApi.Validators;

internal static class SlugRules
{
    public static IRuleBuilderOptions<T, string> ValidSlug<T>(this IRuleBuilder<T, string> rule) =>
        rule.RequiredText(100)
            .Matches("^[a-z0-9]+(-[a-z0-9]+)*$").WithMessage("Slug yalnız kiçik latın hərfləri, rəqəm və tire ola bilər.");
}

internal static class SeoRules
{
    public const int MaxTitle = 70;
    public const int MaxDescription = 300;
    public const int MaxAlt = 250;

    /// <summary>Empty is allowed: the slug is generated.</summary>
    public static IRuleBuilderOptions<T, string?> OptionalSlug<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(slug => string.IsNullOrWhiteSpace(slug) || SlugHelper.IsValid(slug.Trim()))
            .WithMessage("Slug yalnız kiçik latın hərfləri, rəqəm və tire ola bilər (maksimum 100 simvol).");

    public static void MetaRules<T>(this AbstractValidator<T> validator,
        System.Linq.Expressions.Expression<Func<T, LocalizedText>> title,
        System.Linq.Expressions.Expression<Func<T, LocalizedText>> description)
    {
        validator.RuleFor(title).OptionalLocalized(MaxTitle);
        validator.RuleFor(description).OptionalLocalized(MaxDescription);
    }
}

public class ServicePostDTOValidator : AbstractValidator<ServicePostDTO>
{
    public ServicePostDTOValidator()
    {
        RuleFor(x => x.Slug).OptionalSlug();
        this.MetaRules(x => x.MetaTitle, x => x.MetaDescription);
        RuleFor(x => x.Icon).RequiredText(50);
        RuleFor(x => x.Tag).RequiredLocalized(100);
        RuleFor(x => x.Title).RequiredLocalized(250);
        RuleFor(x => x.Text).RequiredLocalized(2000);
        RuleFor(x => x.Points).ValidList();
    }
}

public class ProductPostDTOValidator : AbstractValidator<ProductPostDTO>
{
    public ProductPostDTOValidator()
    {
        RuleFor(x => x.Slug).OptionalSlug();
        this.MetaRules(x => x.MetaTitle, x => x.MetaDescription);
        RuleFor(x => x.Kind).RequiredText(50);
        RuleFor(x => x.Name).RequiredText(150);
        RuleFor(x => x.Status).IsInEnum();
        RuleFor(x => x.Accent).RequiredText(20)
            .Matches("^#[0-9A-Fa-f]{6}$").WithMessage("Rəng #RRGGBB formatında olmalıdır.");
        RuleFor(x => x.Tag).RequiredLocalized(100);
        RuleFor(x => x.Text).RequiredLocalized(2000);
        RuleFor(x => x.Features).ValidList();
    }
}

public class StatPostDTOValidator : AbstractValidator<StatPostDTO>
{
    public StatPostDTOValidator()
    {
        RuleFor(x => x.Value).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Suffix).NotNull().MaximumLength(20);
        RuleFor(x => x.Label).RequiredLocalized(150);
    }
}

public class ContentBlockPostDTOValidator : AbstractValidator<ContentBlockPostDTO>
{
    public ContentBlockPostDTOValidator()
    {
        RuleFor(x => x.Section).IsInEnum();
        RuleFor(x => x.Icon).MaximumLength(50);
        RuleFor(x => x.Title).OptionalLocalized(250);
        RuleFor(x => x.Subtitle).OptionalLocalized(250);
        RuleFor(x => x.Text).RequiredLocalized(4000);
    }
}

public class TechGroupPostDTOValidator : AbstractValidator<TechGroupPostDTO>
{
    public TechGroupPostDTOValidator()
    {
        RuleFor(x => x.Slug).ValidSlug();
        RuleFor(x => x.Label).RequiredLocalized(150);
        RuleFor(x => x.Items).Must(ValidationRules.IsValidList)
            .WithMessage("Maksimum 20 element, hər biri boş olmamalı və 200 simvolu keçməməlidir.");
    }
}

public class ServicePutDTOValidator : AbstractValidator<ServicePutDTO>
{
    public ServicePutDTOValidator() => Include(new ServicePostDTOValidator());
}

public class ProductPutDTOValidator : AbstractValidator<ProductPutDTO>
{
    public ProductPutDTOValidator() => Include(new ProductPostDTOValidator());
}

public class StatPutDTOValidator : AbstractValidator<StatPutDTO>
{
    public StatPutDTOValidator() => Include(new StatPostDTOValidator());
}

public class ContentBlockPutDTOValidator : AbstractValidator<ContentBlockPutDTO>
{
    public ContentBlockPutDTOValidator() => Include(new ContentBlockPostDTOValidator());
}

public class TechGroupPutDTOValidator : AbstractValidator<TechGroupPutDTO>
{
    public TechGroupPutDTOValidator() => Include(new TechGroupPostDTOValidator());
}
