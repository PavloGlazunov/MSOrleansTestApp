using Eshop.Customer.Application;
using Eshop.Order.Application;
using Eshop.Product.Application;
using Eshop.Shared.DTOs;
using Mapster;
using Microsoft.Extensions.DependencyInjection;
using static Eshop.UnitTests.TestData;

namespace Eshop.UnitTests.Application;

public class MappingTests
{
    static MappingTests() =>
        new ServiceCollection().AddCustomerApplication().AddProductApplication().AddOrderApplication();

    [Fact]
    public void Order_MapsItemsStatusAndTotal()
    {
        var order = Order.Domain.Order.Create(Guid.NewGuid());
        var productId = Guid.NewGuid();
        order.AddItem(productId, Usd(2m), 3);

        var dto = order.Adapt<OrderDto>();

        Assert.Equal("Draft", dto.Status);
        Assert.Equal(6m, dto.Total);
        Assert.Equal("USD", dto.Currency);
        Assert.Equal(new OrderItemDto(productId, new MoneyDto(2m, "USD"), 3), Assert.Single(dto.Items));
    }

    [Fact]
    public void Customer_MapsEmailValue() =>
        Assert.Equal("john@example.com", NewCustomer().Adapt<CustomerDto>().Email);

    [Fact]
    public void Product_MapsSkuAndPrice()
    {
        var dto = NewProduct(price: 7m, sku: "abc").Adapt<ProductDto>();

        Assert.Equal("ABC", dto.Sku);
        Assert.Equal(new MoneyDto(7m, "USD"), dto.Price);
    }
}
