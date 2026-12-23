using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StorePilot.Domain.Entities;

namespace StorePilot.Infrastructure.Data.Configurations;

internal sealed class SaleReturnItemConfiguration : IEntityTypeConfiguration<SaleReturnItem>
{
    public void Configure(EntityTypeBuilder<SaleReturnItem> builder)
    {
        builder.ToTable("SaleReturnItems", table =>
        {
            table.HasCheckConstraint(
                "CK_SaleReturnItems_Quantity",
                "\"Quantity\" > 0");

            table.HasCheckConstraint(
                "CK_SaleReturnItems_UnitPrice",
                "\"UnitPriceSnapshot\" > 0");

            table.HasCheckConstraint(
                "CK_SaleReturnItems_LineTotal",
                "\"LineTotal\" > 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Quantity)
            .HasPrecision(18, 3);

        builder.Property(x => x.UnitPriceSnapshot)
            .HasPrecision(18, 2);

        builder.Property(x => x.LineTotal)
            .HasPrecision(18, 2);

        builder.HasOne(x => x.SaleReturn)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.SaleReturnId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.SaleInvoiceItem)
            .WithMany()
            .HasForeignKey(x => x.SaleInvoiceItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.SaleReturnId,
            x.SaleInvoiceItemId
        })
        .IsUnique()
        .HasDatabaseName("UQ_SaleReturnItems_Return_InvoiceItem");

        builder.HasIndex(x => x.SaleInvoiceItemId);
    }
}
