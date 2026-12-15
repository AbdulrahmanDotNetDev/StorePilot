using FluentValidation;
using StorePilot.Application.Common.Normalizers;
using StorePilot.Application.Dtos.Products;

namespace StorePilot.Application.Validators.Products;

public sealed class CreateProductDtoValidator
    : AbstractValidator<CreateProductDto>
{
    public CreateProductDtoValidator()
    {
        RuleFor(dto => dto.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Product name is required.")
            .Must(name =>
                DataNormalizer.NormalizeName(name).Length <= 50)
            .WithMessage("Product name cannot exceed 50 characters.");

        RuleFor(dto => dto.Code)
            .Must(code =>
                ProductDataNormalizer.NormalizeCode(code) is not
                { Length: > 20 })
            .WithMessage("Product code cannot exceed 20 characters.");

        RuleFor(dto => dto.SalePrice)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Sale price cannot be negative.");

        RuleFor(dto => dto.PurchasePrice)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Purchase price cannot be negative.");

        RuleFor(dto => dto.MinQuantity)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Minimum quantity cannot be negative.");

        RuleFor(dto => dto.UnitId)
            .GreaterThan(0)
            .WithMessage("A valid unit is required.");

        RuleFor(dto => dto.GroupId)
            .GreaterThan(0)
            .WithMessage("A valid product group is required.");

        RuleFor(dto => dto.Notes)
            .Must(notes =>
                DataNormalizer.NormalizeOptionalText(notes) is not
                { Length: > 100 })
            .WithMessage("Notes cannot exceed 100 characters.");
    }
}
