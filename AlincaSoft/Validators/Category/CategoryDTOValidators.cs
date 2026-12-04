using FluentValidation;

namespace AlincaSoftApi.Validators;

public class CategoryPostDTOValidator : AbstractValidator<CategoryPostDTO>
{
    public CategoryPostDTOValidator() => RuleFor(x => x.Name).RequiredText(100);
}

public class CategoryPutDTOValidator : AbstractValidator<CategoryPutDTO>
{
    public CategoryPutDTOValidator() => Include(new CategoryPostDTOValidator());
}
