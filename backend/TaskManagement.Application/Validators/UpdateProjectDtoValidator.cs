using FluentValidation;
using TaskManagement.Application.DTOs;

namespace TaskManagement.Application.Validators
{
    /// <summary>
    /// Validator for UpdateProjectDto.
    /// </summary>
    public class UpdateProjectDtoValidator : AbstractValidator<UpdateProjectDto>
    {
        public UpdateProjectDtoValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Project ID must be greater than 0.");

            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Project name is required.")
                .MaximumLength(200)
                .WithMessage("Project name must not exceed 200 characters.")
                .Matches(@"^[a-zA-Z0-9\s\-_\.]+$")
                .WithMessage(
                    "Project name can only contain letters, numbers, spaces, hyphens, underscores, and periods."
                );

            RuleFor(x => x.Description)
                .MaximumLength(1000)
                .WithMessage("Project description must not exceed 1000 characters.")
                .When(x => x.Description != null);
        }
    }
}
