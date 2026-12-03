using System.ComponentModel.DataAnnotations;

namespace StorePilot.Domain.Entities;

public sealed class Person
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(20)]
    public string? Phone { get; set; }

    [MaxLength(250)]
    public string? Address { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public Customer? Customer { get; set; }

    public Supplier? Supplier { get; set; }
}
