namespace YurttaYika.Entity.Models;

/// <summary>
/// The columns every table has. All times are UTC.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// When the row was soft deleted, or <c>null</c> while it is in use.
    /// </summary>
    public DateTime? DeletedAt { get; set; }
}
