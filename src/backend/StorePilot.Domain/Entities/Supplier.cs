using System.ComponentModel.DataAnnotations;

namespace StorePilot.Domain.Entities;

public sealed class Supplier
{
    public int PersonId { get; set; }

    public Person Person { get; set; } = null!;

    public DateTime CreatedAtUtc { get; set; }

    public bool IsActive { get; set; } = true;
}
