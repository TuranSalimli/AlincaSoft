using FluentValidation;

namespace AlincaSoftApi.Validators;

public class ContactInfoPutDTOValidator : AbstractValidator<ContactInfoPutDTO>
{
    public ContactInfoPutDTOValidator()
    {
        RuleFor(x => (string?)x.PhoneNumber).ValidPhone().OverridePropertyName(nameof(ContactInfoPutDTO.PhoneNumber));
        RuleFor(x => x.Email).ValidEmail();
        RuleFor(x => x.Address).MaximumLength(500);
        RuleFor(x => x.Instagram).OptionalUrl();
        RuleFor(x => x.Facebook).OptionalUrl();
        RuleFor(x => x.LinkedIn).OptionalUrl();
        RuleFor(x => x.YouTube).OptionalUrl();
        RuleFor(x => x.GitHub).OptionalUrl();
    }
}
