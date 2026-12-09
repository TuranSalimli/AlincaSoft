using AlincaSoftApi.DTOs.BlogDTOs;
using FluentValidation;

namespace AlincaSoftApi.Validators.Blog
{
    public class BlogPostDTOValidator : AbstractValidator<BlogPostDTO>
    {
        public BlogPostDTOValidator()
        {
            RuleFor(x => x.Title)
          .NotEmpty().WithMessage("Title boş ola bilməz")
          .MaximumLength(200);

            RuleFor(x => x.Subtitle)
                .MaximumLength(300)
                .When(x => !string.IsNullOrEmpty(x.Subtitle));

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description boş ola bilməz");

            RuleFor(x => x.Image)
                .NotNull().WithMessage("Şəkil mütləqdir");
        }

    }
    public class BlogPutDTOValidator : AbstractValidator<BlogPutDTO>
    {
        public BlogPutDTOValidator()
        {

        }
    }
}
