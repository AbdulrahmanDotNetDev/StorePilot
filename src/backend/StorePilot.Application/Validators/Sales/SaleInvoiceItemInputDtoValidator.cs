using FluentValidation;
using StorePilot.Application.Dtos.Sales;

namespace StorePilot.Application.Validators.Sales;

public sealed class SaleInvoiceItemInputDtoValidator : AbstractValidator<SaleInvoiceItemInputDto>
{
    public SaleInvoiceItemInputDtoValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0)
            .WithMessage("A valid product is required.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than zero.")
            .Must(quantity => decimal.Round(quantity, 3) == quantity)
            .WithMessage("Quantity cannot have more than three decimal places.");

        RuleFor(x => x.UnitPrice)
            .GreaterThan(0)
            .WithMessage("Unit price must be greater than zero.")
            .Must(price => decimal.Round(price, 2) == price)
            .WithMessage("Unit price cannot have more than two decimal places.");
    }
}
