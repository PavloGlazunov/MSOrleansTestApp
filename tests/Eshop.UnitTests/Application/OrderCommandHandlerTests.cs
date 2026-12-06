using Eshop.Order.Application.CommandHandlers;
using Eshop.Order.Application.Commands;
using Eshop.Order.Domain;
using Eshop.UnitTests.Fakes;
using static Eshop.UnitTests.TestData;

namespace Eshop.UnitTests.Application;

public class OrderCommandHandlerTests
{
    private readonly InMemoryRepository<Order.Domain.Order> _orders = new();
    private readonly InMemoryRepository<Customer.Domain.Customer> _customers = new(NewCustomer());
    private readonly InMemoryRepository<Product.Domain.Product> _products = new(NewProduct(price: 3m));
    private readonly RecordingEventPublisher _publisher = new();

    private Guid CustomerId => _customers.Items.Keys.Single();
    private Guid ProductId => _products.Items.Keys.Single();

    private CreateOrderCommandHandler CreateHandler() => new(_orders, _customers, _products, _publisher);

    [Fact]
    public async Task Create_UnknownCustomer_ReturnsNotFound()
    {
        var result = await CreateHandler().Handle(new CreateOrderCommand(Guid.NewGuid(), []), TestContext.Current.CancellationToken);

        AssertError(result, "Customer.NotFound");
        Assert.Empty(_orders.Items);
    }

    [Fact]
    public async Task Create_UnknownProduct_ReturnsNotFoundAndSavesNothing()
    {
        var command = new CreateOrderCommand(CustomerId, [new OrderLine(Guid.NewGuid(), 1)]);

        var result = await CreateHandler().Handle(command, TestContext.Current.CancellationToken);

        AssertError(result, "Product.NotFound");
        Assert.Empty(_orders.Items);
        Assert.Empty(_publisher.Published);
    }

    [Fact]
    public async Task Create_ValidCommand_SavesOrderWithCatalogPriceAndPublishesCreated()
    {
        var command = new CreateOrderCommand(CustomerId, [new OrderLine(ProductId, 2)]);

        var orderId = Ok(await CreateHandler().Handle(command, TestContext.Current.CancellationToken));

        var order = _orders.Items[orderId];
        Assert.Equal(6m, order.Total);
        Assert.IsType<OrderCreated>(Assert.Single(_publisher.Published));
    }

    [Fact]
    public async Task Confirm_UnknownOrder_ReturnsNotFound()
    {
        var handler = new ConfirmOrderCommandHandler(_orders, _publisher);

        var result = await handler.Handle(new ConfirmOrderCommand(Guid.NewGuid()), TestContext.Current.CancellationToken);

        AssertError(result, "Order.NotFound");
    }

    [Fact]
    public async Task Confirm_DraftOrder_PublishesConfirmed()
    {
        var ct = TestContext.Current.CancellationToken;
        var orderId = Ok(await CreateHandler().Handle(new CreateOrderCommand(CustomerId, [new OrderLine(ProductId, 1)]), ct));
        _publisher.Published.Clear();

        var result = await new ConfirmOrderCommandHandler(_orders, _publisher).Handle(new ConfirmOrderCommand(orderId), ct);

        AssertSuccess(result);
        Assert.Equal(OrderStatus.Confirmed, _orders.Items[orderId].Status);
        Assert.IsType<OrderConfirmed>(Assert.Single(_publisher.Published));
    }

    [Fact]
    public async Task AddItem_ConfirmedOrder_ReturnsConflict()
    {
        var ct = TestContext.Current.CancellationToken;
        var orderId = Ok(await CreateHandler().Handle(new CreateOrderCommand(CustomerId, [new OrderLine(ProductId, 1)]), ct));
        await new ConfirmOrderCommandHandler(_orders, _publisher).Handle(new ConfirmOrderCommand(orderId), ct);

        var result = await new AddOrderItemCommandHandler(_orders, _products, _publisher)
            .Handle(new AddOrderItemCommand(orderId, ProductId, 1), ct);

        AssertError(result, "Order.NotDraft");
    }
}
