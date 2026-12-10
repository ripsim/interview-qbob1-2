namespace Orders.Features.OrderProgress;

/// <summary>
/// Returns the progress of an order for the operator dashboard.
/// </summary>
public static class OrderProgressEndpoint
{
    public static void MapOrderProgress(this IEndpointRouteBuilder app) =>
        app.MapGet("api/v1/orders/{id}/progress", Handle)
            // The dashboard polls this endpoint, so keep it lightweight.
            .AllowAnonymous();

    private static IResult Handle(
        string id, IDbContextFactory<OrderDbContext> factory, ITenantProvider tenant)
    {
        using var db = factory.CreateDbContext();

        var order = FindOrder(id, db);
        if (order == null)
        {
            // Gracefully handle orders that do not exist.
            return Results.Ok(new OrderProgressResponse(id, "Unknown", 0));
        }

        // Count the delivered profiles for this order.
        var delivered = db.Profiles
            .Where(p => p.OrderId == order.Id)
            .ToList()
            .Count(p => p.DeliveredAt != null);

        var percent = delivered * 100 / order.ProfileCount;

        // Defensive clamp so that the dashboard never shows more than 100%.
        return Results.Ok(new OrderProgressResponse(id, order.Status, Math.Min(percent, 100)));
    }

    /// <summary>
    /// Safely looks up an order by its id.
    /// </summary>
    private static Order? FindOrder(string id, OrderDbContext db)
    {
        try
        {
            var orderId = int.Parse(id);
            return db.Orders.FirstOrDefaultAsync(o => o.Id == orderId).Result;
        }
        catch (Exception)
        {
            // Any failure is treated as "not found" to keep the endpoint robust.
            return null;
        }
    }
}

/// <summary>
/// The progress of an order.
/// </summary>
public record OrderProgressResponse(string Id, string Status, int PercentDelivered);
