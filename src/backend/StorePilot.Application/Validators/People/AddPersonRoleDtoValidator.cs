using FluentValidation;
using StorePilot.Application.Common;
using StorePilot.Application.Dtos.People;

namespace StorePilot.Application.Validators.People;

public sealed class AddPersonRoleDtoValidator : AbstractValidator<AddPersonRoleDto>
{
    public AddPersonRoleDtoValidator()
    {
        RuleFor(dto => dto.Notes)
            .Must(value =>
                PersonDataNormalizer.NormalizeOptionalText(value) is not
                { Length: > 500 })
            .WithMessage("Notes cannot exceed 500 characters.");
    }
}
