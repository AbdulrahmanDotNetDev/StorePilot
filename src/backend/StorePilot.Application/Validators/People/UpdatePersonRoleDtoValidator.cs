using FluentValidation;
using StorePilot.Application.Common;
using StorePilot.Application.Dtos.People;

namespace StorePilot.Application.Validators.People;

public sealed class UpdatePersonRoleDtoValidator : AbstractValidator<UpdatePersonRoleDto>
{
    public UpdatePersonRoleDtoValidator()
    {
        RuleFor(dto => dto.Notes)
            .Must(value =>
                PersonDataNormalizer.NormalizeOptionalText(value) is not
                { Length: > 500 })
            .WithMessage("Notes cannot exceed 500 characters.");
    }
}
