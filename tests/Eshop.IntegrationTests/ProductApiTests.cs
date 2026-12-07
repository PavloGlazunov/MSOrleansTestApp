using System.Net;
using System.Net.Http.Json;
using Eshop.Product.Application.Commands;
using Eshop.Shared.DTOs;

namespace Eshop.IntegrationTests;

public class ProductApiTests(EshopApiFactory factory) : ApiTest(factory)
{
    [Fact]
    public async Task Create_ThenGet_ReturnsNormalizedSkuAndCurrency()
    {
        var sku = UniqueSku();
        var id = await CreateProduct(9.99m, "usd", sku);

        var product = await Get<ProductDto>($"/products/{id}");

        Assert.Equal(new ProductDto(id, "Widget", new MoneyDto(9.99m, "USD"), sku.ToUpperInvariant()), product);
        Assert.Contains(await Get<List<ProductDto>>("/products"), p => p.Id == id);
    }

    [Fact]
    public async Task Create_DuplicateSkuInOtherCase_Returns409()
    {
        var sku = UniqueSku();
        await CreateProduct(1m, sku: sku);

        var response = await Client.PostAsJsonAsync("/products",
            new CreateProductCommand("Copy", new MoneyDto(1m, "USD"), sku.ToUpperInvariant()), Ct);

        await AssertProblem(response, HttpStatusCode.Conflict, "Product.SkuTaken");
    }

    [Theory]
    [InlineData(-1, "USD", "Money.NegativeAmount")]
    [InlineData(1, "US", "Money.InvalidCurrency")]
    public async Task Create_InvalidPrice_Returns400(decimal amount, string currency, string code)
    {
        var response = await Client.PostAsJsonAsync("/products",
            new CreateProductCommand("Widget", new MoneyDto(amount, currency), UniqueSku()), Ct);

        await AssertProblem(response, HttpStatusCode.BadRequest, code);
    }

    [Fact]
    public async Task ChangePrice_PersistsNewPrice()
    {
        var id = await CreateProduct(2.5m);

        AssertNoContent(await Client.PutAsJsonAsync($"/products/{id}/price", new MoneyDto(3m, "USD"), Ct));

        Assert.Equal(new MoneyDto(3m, "USD"), (await Get<ProductDto>($"/products/{id}")).Price);
    }

    [Fact]
    public async Task ChangePrice_UnknownProduct_Returns404()
    {
        var response = await Client.PutAsJsonAsync($"/products/{Guid.NewGuid()}/price", new MoneyDto(3m, "USD"), Ct);

        await AssertProblem(response, HttpStatusCode.NotFound, "Product.NotFound");
    }
}
