namespace Orders.Features.OrderDetails;

/// <summary>Returns one order of the caller's tenant.</summary>
public static class OrderDetailsEndpoint
{
    public static void MapOrderDetails(this IEndpointRouteBuilder app) =>
        app.MapGet("api/v1/orders/{id:int}", HandleAsync)
            .RequirePermission(Permissions.OrdersRead);


    private static async Task<IResult> HandleAsync(
        int id, IDbContextFactory<OrderDbContext> factory, ITenantProvider tenant, CancellationToken ct)
    {
        await using var db = await factory.CreateDbContextAsync(ct);

        var order = await db.Orders
            .Where(o => o.TenantId == tenant.TenantId && !o.IsDeleted) 
            .FirstOrDefaultAsync(o => o.Id == id, ct);

        return order is null ? Results.NotFound() : Results.Ok(order.ToResponse());
    }
}
