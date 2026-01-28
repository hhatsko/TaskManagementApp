using FluentValidation;
using TaskManagement.Application.DTOs;

namespace TaskManagement.Application.Validators
{
    /// <summary>
    /// Validator for UpdateTaskStatusDto.
    /// </summary>
    public class UpdateTaskStatusDtoValidator : AbstractValidator<UpdateTaskStatusDto>
    {
        public UpdateTaskStatusDtoValidator()
        {
            RuleFor(x => x.TaskId).GreaterThan(0).WithMessage("Task ID must be greater than 0.");

            RuleFor(x => x.NewStatus)
                .IsInEnum()
                .WithMessage(
                    "Invalid status value. Must be ToDo (0), InProgress (1), InReview (2), or Done (3)."
                );
        }
    }
}
