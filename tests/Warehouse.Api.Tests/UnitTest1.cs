using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Warehouse.Api.Tests;

public class UnitTest1
{
    [Fact]
    public async Task CreateStockAdjustment_InvalidQuantity_ReturnsBadRequest()
    {
        using var factory =
            new WebApplicationFactory<Program>();

        using var client = factory.CreateClient();

        var request = new
        {
            productId = Guid.NewGuid(),
            quantityDelta = 2000,
            reason = "Test",
            effectiveAtUtc = DateTime.UtcNow
        };

        var response = await client.PostAsJsonAsync(
            "/api/stock-adjustments",
            request);

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    [Fact]
    public async Task CreateStockAdjustment_ValidRequest_ReturnsOk()
    {
        using var factory =
            new WebApplicationFactory<Program>();

        using var client = factory.CreateClient();

        var productsResponse =
            await client.GetAsync("/api/products");

        var products =
            await productsResponse.Content.ReadFromJsonAsync<
                List<ProductResponse>>();

        var laptop =
            products!.First(p => p.Name == "Laptop");

        var request = new
        {
            productId = laptop.Id,
            quantityDelta = -2,
            reason = "Test stock adjustment",
            effectiveAtUtc = DateTime.UtcNow
        };

        var response = await client.PostAsJsonAsync(
            "/api/stock-adjustments",
            request);

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    [Fact]
    public async Task CreateStockAdjustment_NegativeResultingQuantity_ReturnsBadRequest()
    {
        using var factory =
            new WebApplicationFactory<Program>();

        using var client = factory.CreateClient();

        var productsResponse =
            await client.GetAsync("/api/products");

        var products =
            await productsResponse.Content.ReadFromJsonAsync<
                List<ProductResponse>>();

        var laptop =
            products!.First(p => p.Name == "Laptop");

        var request = new
        {
            productId = laptop.Id,
            quantityDelta = -100,
            reason = "Test negative stock",
            effectiveAtUtc = DateTime.UtcNow
        };

        var response = await client.PostAsJsonAsync(
            "/api/stock-adjustments",
            request);

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    private sealed record ProductResponse(
        Guid Id,
        string Name);
}