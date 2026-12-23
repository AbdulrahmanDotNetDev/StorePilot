using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StorePilot.Domain.Entities;

namespace StorePilot.Infrastructure.Data.Configurations;

internal sealed class SaleInvoiceItemConfiguration : IEntityTypeConfiguration<SaleInvoiceItem>
{
    public void Configure(EntityTypeBuilder<SaleInvoiceItem> builder)
    {
        builder.ToTable("SaleInvoiceItems", table =>
        {
            table.HasCheckConstraint(
                "CK_SaleInvoiceItems_Quantity",
                "\"Quantity\" > 0");

            table.HasCheckConstraint(
                "CK_SaleInvoiceItems_UnitPrice",
                "\"UnitPrice\" > 0");

            table.HasCheckConstraint(
                "CK_SaleInvoiceItems_LineTotal",
                "\"LineTotal\" > 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ProductNameSnapshot)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.UnitNameSnapshot)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(x => x.Quantity)
            .HasPrecision(18, 3);

        builder.Property(x => x.UnitPrice)
            .HasPrecision(18, 2);

        builder.Property(x => x.LineTotal)
            .HasPrecision(18, 2);

        builder.HasOne(x => x.SaleInvoice)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.SaleInvoiceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.SaleInvoiceId);
        builder.HasIndex(x => x.ProductId);
    }
}
