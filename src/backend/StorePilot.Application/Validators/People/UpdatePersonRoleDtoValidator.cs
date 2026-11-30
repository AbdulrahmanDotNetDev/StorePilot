using FluentValidation;
using StorePilot.Application.Dtos.People;

namespace StorePilot.Application.Validators.People;

public sealed class UpdatePersonRoleDtoValidator : AbstractValidator<UpdatePersonRoleDto>
{
    public UpdatePersonRoleDtoValidator()
    {
        RuleFor(dto => dto.Notes)
            .MaximumLength(500)
            .WithMessage("Notes cannot exceed 500 characters.");
    }
}
