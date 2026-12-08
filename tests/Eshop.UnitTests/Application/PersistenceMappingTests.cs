using Eshop.Core.Infrastructure;
using Eshop.Order.Infrastructure;
using Eshop.Order.Domain;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using static Eshop.UnitTests.TestData;

namespace Eshop.UnitTests.Application;

/// <summary>BSON round-trips without a server: private constructors, private setters and the Order items field.</summary>
public class PersistenceMappingTests
{
    static PersistenceMappingTests() => new ServiceCollection().AddOrderInfrastructure().AddInfrastructure();

    private static T RoundTrip<T>(T entity) => BsonSerializer.Deserialize<T>(entity.ToBsonDocument());

    [Fact]
    public void Order_RoundTripsItemsStatusAndId()
    {
        var order = Order.Domain.Order.Create(Guid.NewGuid());
        var productId = Guid.NewGuid();
        order.AddItem(productId, Usd(2m), 3);
        order.Confirm();

        var document = order.ToBsonDocument();
        var loaded = RoundTrip(order);

        Assert.Equal("Confirmed", document["Status"].AsString);
        Assert.False(document.Contains("Total"));
        Assert.Equal(order.Id, loaded.Id);
        Assert.Equal(order.CustomerId, loaded.CustomerId);
        Assert.Equal(OrderStatus.Confirmed, loaded.Status);
        var item = Assert.Single(loaded.Items);
        Assert.Equal((productId, Usd(2m), 3), (item.ProductId, item.UnitPrice, item.Quantity));
        Assert.Empty(loaded.DequeueEvents());
    }

    [Fact]
    public void Customer_RoundTripsEmailValueObject()
    {
        var customer = NewCustomer();

        var loaded = RoundTrip(customer);

        Assert.Equal((customer.Id, customer.Email, customer.Name), (loaded.Id, loaded.Email, loaded.Name));
    }

    [Fact]
    public void Product_RoundTripsMoneyAndSku()
    {
        var product = NewProduct(price: 9.99m, sku: "x-1");

        var document = product.ToBsonDocument();
        var loaded = RoundTrip(product);

        Assert.Equal(BsonType.Decimal128, document["Price"]["Amount"].BsonType);
        Assert.Equal((product.Price, product.Sku, product.Name), (loaded.Price, loaded.Sku, loaded.Name));
    }
}
