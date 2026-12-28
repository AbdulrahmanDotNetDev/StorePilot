using FluentValidation;
using StorePilot.Application.Dtos.Sales;

namespace StorePilot.Application.Validators.Sales;

public sealed class UpdateSaleInvoiceDtoValidator : AbstractValidator<UpdateSaleInvoiceDto>
{
    public UpdateSaleInvoiceDtoValidator()
    {
        RuleFor(x => x.InvoiceDate)
            .NotEqual(default(DateTime))
            .WithMessage("Invoice date is required.");

        RuleFor(x => x.SaleType)
            .IsInEnum()
            .WithMessage("Invalid sale type.");

        RuleFor(x => x.Notes)
            .MaximumLength(500)
            .WithMessage("Notes cannot exceed 500 characters.");

        RuleFor(x => x.Items)
            .NotEmpty()
            .WithMessage("An invoice must contain at least one item.");

        RuleForEach(x => x.Items)
            .SetValidator(new SaleInvoiceItemInputDtoValidator());
    }
}
