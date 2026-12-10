namespace Orders.Entities;

public class Profile
{
    public long Id { get; set; }
    public int OrderId { get; set; }
    public string IccId { get; set; } = string.Empty;
    public DateTimeOffset? DeliveredAt { get; set; }
    /// <summary>A profile that a retry replaced. The order no longer counts it.</summary>
    public bool IsDeleted { get; set; }
}
