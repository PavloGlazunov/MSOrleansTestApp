using System.Net;
using System.Net.Http.Json;
using Eshop.Order.Application.Commands;
using Eshop.Shared.DTOs;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Eshop.IntegrationTests;

public class OrderApiTests(EshopApiFactory factory) : ApiTest(factory)
{
    private async Task<Guid> CreateOrder(params OrderLine[] items)
    {
        var response = await Client.PostAsJsonAsync("/orders", new CreateOrderCommand(await CreateCustomer(), items), Ct);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return await response.Content.ReadFromJsonAsync<Guid>(Ct);
    }

    private Task<HttpResponseMessage> AddItem(Guid orderId, Guid productId, int quantity) =>
        Client.PostAsJsonAsync($"/orders/{orderId}/items", new { productId, quantity }, Ct);

    private Task<HttpResponseMessage> Post(string url) => Client.PostAsync(url, null, Ct);

    [Fact]
    public async Task Create_UnknownCustomer_Returns404()
    {
        var response = await Client.PostAsJsonAsync("/orders", new CreateOrderCommand(Guid.NewGuid(), []), Ct);

        await AssertProblem(response, HttpStatusCode.NotFound, "Customer.NotFound");
    }

    [Fact]
    public async Task Create_UnknownProduct_Returns404()
    {
        var command = new CreateOrderCommand(await CreateCustomer(), [new OrderLine(Guid.NewGuid(), 1)]);

        await AssertProblem(await Client.PostAsJsonAsync("/orders", command, Ct), HttpStatusCode.NotFound, "Product.NotFound");
    }

    [Fact]
    public async Task AddItems_MergesSameProductAndUsesCatalogPrice()
    {
        var a = await CreateProduct(10m);
        var b = await CreateProduct(3m);
        var orderId = await CreateOrder(new OrderLine(a, 2));

        AssertNoContent(await AddItem(orderId, b, 1));
        AssertNoContent(await AddItem(orderId, b, 2));

        var order = await Get<OrderDto>($"/orders/{orderId}");
        Assert.Equal("Draft", order.Status);
        Assert.Equal(29m, order.Total);
        Assert.Equal("USD", order.Currency);
        Assert.Equal(3, Assert.Single(order.Items, i => i.ProductId == b).Quantity);
        Assert.Contains(await Get<List<OrderDto>>("/orders"), o => o.Id == orderId);
    }

    [Fact]
    public async Task AddItem_ConcurrentRequests_DoNotLoseUpdates()
    {
        var product = await CreateProduct(2m);
        var orderId = await CreateOrder();

        var responses = await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => AddItem(orderId, product, 1)));

        Assert.All(responses, AssertNoContent);
        var order = await Get<OrderDto>($"/orders/{orderId}");
        Assert.Equal(20, Assert.Single(order.Items).Quantity);
        Assert.Equal(40m, order.Total);
    }

    [Fact]
    public async Task AddItem_ZeroQuantity_Returns400() =>
        await AssertProblem(await AddItem(await CreateOrder(), await CreateProduct(1m), 0), HttpStatusCode.BadRequest, "Order.InvalidQuantity");

    [Fact]
    public async Task AddItem_OtherCurrency_Returns409()
    {
        var orderId = await CreateOrder(new OrderLine(await CreateProduct(1m, "USD"), 1));

        await AssertProblem(await AddItem(orderId, await CreateProduct(1m, "EUR"), 1), HttpStatusCode.Conflict, "Order.CurrencyMismatch");
    }

    [Fact]
    public async Task RemoveItem_RemovesItAndSecondRemoveReturns404()
    {
        var a = await CreateProduct(10m);
        var b = await CreateProduct(3m);
        var orderId = await CreateOrder(new OrderLine(a, 2), new OrderLine(b, 1));

        AssertNoContent(await Client.DeleteAsync($"/orders/{orderId}/items/{b}", Ct));
        await AssertProblem(await Client.DeleteAsync($"/orders/{orderId}/items/{b}", Ct), HttpStatusCode.NotFound, "Order.ItemNotFound");

        Assert.Equal(20m, (await Get<OrderDto>($"/orders/{orderId}")).Total);
    }

    [Fact]
    public async Task Confirm_ThenChanges_Return409()
    {
        var product = await CreateProduct(5m);
        var orderId = await CreateOrder(new OrderLine(product, 1));

        AssertNoContent(await Post($"/orders/{orderId}/confirm"));

        Assert.Equal("Confirmed", (await Get<OrderDto>($"/orders/{orderId}")).Status);
        await AssertProblem(await AddItem(orderId, product, 1), HttpStatusCode.Conflict, "Order.NotDraft");
        await AssertProblem(await Post($"/orders/{orderId}/confirm"), HttpStatusCode.Conflict, "Order.NotDraft");
    }

    [Fact]
    public async Task Confirm_EmptyOrder_Returns409() =>
        await AssertProblem(await Post($"/orders/{await CreateOrder()}/confirm"), HttpStatusCode.Conflict, "Order.Empty");

    [Fact]
    public async Task Cancel_ConfirmedOrder_ThenCancelAgainReturns409()
    {
        var orderId = await CreateOrder(new OrderLine(await CreateProduct(5m), 1));
        await Post($"/orders/{orderId}/confirm");

        AssertNoContent(await Post($"/orders/{orderId}/cancel"));
        await AssertProblem(await Post($"/orders/{orderId}/cancel"), HttpStatusCode.Conflict, "Order.AlreadyCancelled");

        Assert.Equal("Cancelled", (await Get<OrderDto>($"/orders/{orderId}")).Status);
    }

    [Fact]
    public async Task Get_UnknownOrder_Returns404() =>
        await AssertProblem(await Client.GetAsync($"/orders/{Guid.NewGuid()}", Ct), HttpStatusCode.NotFound, "Order.NotFound");

    [Fact]
    public async Task StoredDocument_UsesStringStatusUuidIdsAndDecimal128()
    {
        var orderId = await CreateOrder(new OrderLine(await CreateProduct(10m), 2));

        var orders = Factory.Services.GetRequiredService<IMongoDatabase>().GetCollection<BsonDocument>("OrderCollection");
        var document = await orders.Find(new BsonDocument("_id", new BsonBinaryData(orderId, GuidRepresentation.Standard)))
            .SingleAsync(Ct);

        Assert.Equal("Draft", document["Status"].AsString);
        var item = document["Items"].AsBsonArray.Single().AsBsonDocument;
        Assert.Equal(BsonType.Decimal128, item["UnitPrice"]["Amount"].BsonType);
        Assert.Equal(2, item["Quantity"].AsInt32);
    }
}
