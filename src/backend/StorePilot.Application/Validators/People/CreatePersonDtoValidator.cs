using FluentValidation;
using StorePilot.Application.Common;
using StorePilot.Application.Dtos.People;

namespace StorePilot.Application.Validators.People;

public sealed class CreatePersonDtoValidator : AbstractValidator<CreatePersonDto>
{
    public CreatePersonDtoValidator()
    {
        RuleFor(dto => dto.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage("Person name is required.")
            .Must(name =>
                PersonDataNormalizer.NormalizeName(name).Length <= 100)
            .WithMessage("Person name cannot exceed 100 characters.");

        RuleFor(dto => dto.Phone)
            .Must(phone =>
                PersonDataNormalizer.NormalizePhone(phone) is not
                { Length: > 20 })
            .WithMessage("Phone cannot exceed 20 characters.");

        RuleFor(dto => dto.Address)
            .Must(value =>
                PersonDataNormalizer.NormalizeOptionalText(value) is not
                { Length: > 250 })
            .WithMessage("Address cannot exceed 250 characters.");

        RuleFor(dto => dto.Notes)
            .Must(value =>
                PersonDataNormalizer.NormalizeOptionalText(value) is not
                { Length: > 500 })
            .WithMessage("Notes cannot exceed 500 characters.");
    }
}
