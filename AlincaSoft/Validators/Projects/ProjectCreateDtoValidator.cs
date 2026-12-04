using AlincaSoftApi.DTOs.Projects;
using FluentValidation;

namespace AlincaSoftApi.Validators.Projects
{
    public class ProjectCreateDtoValidator : AbstractValidator<ProjectCreateDto>
    {
        public ProjectCreateDtoValidator()
        {
            RuleFor(x => x.CategoryId)
      .NotEmpty()
      .WithMessage("Kateqoriya seçilməlidir.");

            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("Layihənin adı boş ola bilməz.")
                .MaximumLength(250)
                .WithMessage("Layihənin adı maksimum 250 simvol ola bilər.");

            RuleFor(x => x.Subtitle)
                .NotEmpty()
                .WithMessage("Alt başlıq boş ola bilməz.")
                .MaximumLength(1024)
                .WithMessage("Alt başlıq maksimum 1024 simvol ola bilər.");

            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage("Layihənin açıqlaması boş ola bilməz.");

            RuleFor(x => x.Link)
                .MaximumLength(500)
                .WithMessage("Link maksimum 500 simvol ola bilər.");

            RuleFor(x => x.Image)
                .NotNull()
                .WithMessage("Əsas şəkil mütləq əlavə edilməlidir.");
        }
    }
}
