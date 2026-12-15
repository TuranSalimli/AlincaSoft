using AlincaSoftApi.DTOs.BlogDTOs;
using FluentValidation;

namespace AlincaSoftApi.Validators.Blog
{
    public class BlogPostDTOValidator : AbstractValidator<BlogPostDTO>
    {
        public BlogPostDTOValidator()
        {
            RuleFor(x => x.Title).RequiredText(200);
            RuleFor(x => x.Subtitle).MaximumLength(300).WithMessage("Maksimum 300 simvol ola bilər.");
            RuleFor(x => x.Description).RequiredText(20_000);
            RuleFor(x => x.Image).NotNull().WithMessage("Şəkil mütləqdir.").ValidImage();
            RuleFor(x => x.ImageAlt).OptionalLocalized(SeoRules.MaxAlt);
        }
    }

    /// <summary>The image is optional on update: without a file the current one stays.</summary>
    public class BlogPutDTOValidator : AbstractValidator<BlogPutDTO>
    {
        public BlogPutDTOValidator()
        {
            RuleFor(x => x.Title).RequiredText(200);
            RuleFor(x => x.Subtitle).MaximumLength(300).WithMessage("Maksimum 300 simvol ola bilər.");
            RuleFor(x => x.Description).RequiredText(20_000);
            RuleFor(x => x.Image).ValidImage();
            RuleFor(x => x.ImageAlt).OptionalLocalized(SeoRules.MaxAlt);
        }
    }
}
