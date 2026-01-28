using FluentValidation;
using TaskManagement.Application.DTOs;

namespace TaskManagement.Application.Validators
{
    /// <summary>
    /// Validator for UpdateTaskDto.
    /// </summary>
    public class UpdateTaskDtoValidator : AbstractValidator<UpdateTaskDto>
    {
        public UpdateTaskDtoValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Task ID must be greater than 0.");

            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("Task title is required.")
                .MaximumLength(200)
                .WithMessage("Task title must not exceed 200 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(2000)
                .WithMessage("Task description must not exceed 2000 characters.")
                .When(x => x.Description != null);

            RuleFor(x => x.Priority)
                .IsInEnum()
                .WithMessage(
                    "Invalid priority value. Must be Low (0), Medium (1), High (2), or Critical (3)."
                );

            RuleFor(x => x.DueDate)
                .GreaterThan(DateTime.UtcNow)
                .WithMessage("Due date must be in the future.")
                .When(x => x.DueDate.HasValue);
        }
    }
}
