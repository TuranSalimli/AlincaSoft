using FluentValidation;

namespace AlincaSoftApi.Validators;

public class QuestionPostDTOValidator : AbstractValidator<QuestionPostDTO>
{
    public QuestionPostDTOValidator()
    {
        RuleFor(x => x.FullName).RequiredText(200);
        RuleFor(x => x.Email).ValidEmail();
        RuleFor(x => x.PhoneNumber).ValidPhone().When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));
        RuleFor(x => x.Message).RequiredText(4000);
    }
}

public class ApplicationPostDTOValidator : AbstractValidator<ApplicationPostDTO>
{
    public ApplicationPostDTOValidator()
    {
        RuleFor(x => x.FullName).RequiredText(200);
        RuleFor(x => x.Email).ValidEmail();
        RuleFor(x => (string?)x.PhoneNumber).ValidPhone().OverridePropertyName(nameof(ApplicationPostDTO.PhoneNumber));
        RuleFor(x => x.Services).Must(list => list is { Count: > 0 } && ValidationRules.IsValidList(list))
            .WithMessage("Ən azı bir xidmət seçin.");
        RuleFor(x => x.Company).MaximumLength(200);
        RuleFor(x => x.Budget).MaximumLength(100);
        RuleFor(x => x.Message).MaximumLength(4000);
    }
}

public class MessageStatusPutDTOValidator : AbstractValidator<MessageStatusPutDTO>
{
    public MessageStatusPutDTOValidator() => RuleFor(x => x.Status).IsInEnum();
}
