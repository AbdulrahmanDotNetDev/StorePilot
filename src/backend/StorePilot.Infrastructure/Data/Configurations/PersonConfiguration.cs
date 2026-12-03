using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StorePilot.Domain.Entities;

namespace StorePilot.Infrastructure.Data.Configurations;

internal sealed class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.ToTable("People");

        builder.HasKey(person => person.Id);

        builder.Property(person => person.Id)
            .ValueGeneratedOnAdd();

        builder.Property(person => person.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(person => person.Phone)
            .HasMaxLength(20);

        builder.Property(person => person.Address)
            .HasMaxLength(250);

        builder.Property(person => person.CreatedAtUtc)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(person => person.Notes)
            .HasMaxLength(500);

        builder.HasIndex(person => person.Name)
            .IsUnique()
            .HasDatabaseName("UQ_People_Name");

        builder.HasIndex(person => person.Phone)
            .IsUnique()
            .HasDatabaseName("UQ_People_Phone");

        builder.HasOne(person => person.Customer)
            .WithOne(customer => customer.Person)
            .HasForeignKey<Customer>(customer => customer.PersonId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(person => person.Supplier)
            .WithOne(supplier => supplier.Person)
            .HasForeignKey<Supplier>(supplier => supplier.PersonId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
