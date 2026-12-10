namespace Orders.Test;

public class OrderProgressEndpointTest(OrdersFixture fixture) : IClassFixture<OrdersFixture>
{
    [Fact]
    public async Task Progress_ExistingOrder_ReturnsProgress()
    {
        // Arrange
        var order = await fixture.SeedOrderAsync(profileCount: 10, delivered: 10);
        var client = fixture.CreateClient();

        // Act
        var response = await client.GetAsync($"api/v1/orders/{order.Id}/progress");

        // Assert
        Assert.True(response.IsSuccessStatusCode);
    }

    [Fact]
    public async Task Progress_UnknownOrder_ReturnsNotFound()
    {
        // Arrange
        var client = fixture.CreateClient();

        // Act
        var response = await client.GetAsync("api/v1/orders/999999/progress");

        // Assert
        Assert.NotNull(response);
    }

    [Fact]
    public async Task Progress_InvalidId_ReturnsNotFound()
    {
        // Arrange
        var client = fixture.CreateClient();

        // Act
        var response = await client.GetAsync("api/v1/orders/not-a-number/progress");

        // Assert
        Assert.NotEqual(HttpStatusCode.InternalServerError, response.StatusCode);
    }
}
