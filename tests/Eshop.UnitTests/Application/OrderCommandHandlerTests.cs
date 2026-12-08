using Eshop.Order.Application.CommandHandlers;
using Eshop.Order.Application.Commands;
using Eshop.Order.Application.Grains;
using Eshop.Order.Domain;
using Eshop.UnitTests.Fakes;
using static Eshop.UnitTests.TestData;

namespace Eshop.UnitTests.Application;

public class OrderCommandHandlerTests : IClassFixture<OrderSiloFixture>
{
    private readonly OrderSiloFixture _silo;
    private readonly InMemoryRepository<Customer.Domain.Customer> _customers = new(NewCustomer());
    private readonly InMemoryRepository<Product.Domain.Product> _products = new(NewProduct(price: 3m));

    public OrderCommandHandlerTests(OrderSiloFixture silo)
    {
        _silo = silo;
        _silo.Orders.FailUpdates = false;
        _silo.Orders.FailNextUpdates(0);
        _silo.Publisher.Published.Clear();
    }

    private Guid CustomerId => _customers.Items.Keys.Single();
    private Guid ProductId => _products.Items.Keys.Single();
    private CancellationToken Ct => TestContext.Current.CancellationToken;

    private CreateOrderCommandHandler CreateHandler() => new(_silo.Grains, _customers, _products);
    private ConfirmOrderCommandHandler ConfirmHandler() => new(_silo.Grains);
    private AddOrderItemCommandHandler AddItemHandler() => new(_silo.Grains, _products);

    private async Task<Guid> CreateOrder(int quantity = 1) =>
        Ok(await CreateHandler().Handle(new CreateOrderCommand(CustomerId, [new OrderLine(ProductId, quantity)]), Ct));

    [Fact]
    public async Task Create_UnknownCustomer_ReturnsNotFound()
    {
        var result = await CreateHandler().Handle(new CreateOrderCommand(Guid.NewGuid(), []), Ct);

        AssertError(result, "Customer.NotFound");
        Assert.Empty(_silo.Publisher.Published);
    }

    [Fact]
    public async Task Create_UnknownProduct_ReturnsNotFoundAndSavesNothing()
    {
        var command = new CreateOrderCommand(CustomerId, [new OrderLine(Guid.NewGuid(), 1)]);

        var result = await CreateHandler().Handle(command, Ct);

        AssertError(result, "Product.NotFound");
        Assert.Empty(_silo.Publisher.Published);
    }

    [Fact]
    public async Task Create_InvalidQuantity_ReturnsValidationAndSavesNothing()
    {
        var command = new CreateOrderCommand(CustomerId, [new OrderLine(ProductId, 0)]);

        var result = await CreateHandler().Handle(command, Ct);

        AssertError(result, "Order.InvalidQuantity");
        Assert.Empty(_silo.Publisher.Published);
    }

    [Fact]
    public async Task Create_ValidCommand_SavesOrderWithCatalogPriceAndPublishesCreated()
    {
        var orderId = await CreateOrder(quantity: 2);

        var order = _silo.Orders.Get(orderId)!;
        Assert.Equal(6m, order.Total);
        Assert.IsType<OrderCreated>(Assert.Single(_silo.Publisher.Published));
    }

    [Fact]
    public async Task Confirm_UnknownOrder_ReturnsNotFound()
    {
        var result = await ConfirmHandler().Handle(new ConfirmOrderCommand(Guid.NewGuid()), Ct);

        AssertError(result, "Order.NotFound");
    }

    [Fact]
    public async Task Confirm_DraftOrder_PublishesConfirmed()
    {
        var orderId = await CreateOrder();
        _silo.Publisher.Published.Clear();

        var result = await ConfirmHandler().Handle(new ConfirmOrderCommand(orderId), Ct);

        AssertSuccess(result);
        Assert.Equal(OrderStatus.Confirmed, _silo.Orders.Get(orderId)!.Status);
        Assert.IsType<OrderConfirmed>(Assert.Single(_silo.Publisher.Published));
    }

    [Fact]
    public async Task AddItem_ConfirmedOrder_ReturnsConflict()
    {
        var orderId = await CreateOrder();
        await ConfirmHandler().Handle(new ConfirmOrderCommand(orderId), Ct);

        var result = await AddItemHandler().Handle(new AddOrderItemCommand(orderId, ProductId, 1), Ct);

        AssertError(result, "Order.NotDraft");
    }

    [Fact]
    public async Task AddItem_ConcurrentCalls_DoNotLoseUpdates()
    {
        var orderId = await CreateOrder();

        var results = await Task.WhenAll(Enumerable.Range(0, 20)
            .Select(_ => AddItemHandler().Handle(new AddOrderItemCommand(orderId, ProductId, 1), Ct)));

        Assert.All(results, AssertSuccess);
        Assert.Equal(21, Assert.Single(_silo.Orders.Get(orderId)!.Items).Quantity);
    }

    [Fact]
    public async Task Confirm_StorageFails_ThrowsAndNextCallReloadsStoredState()
    {
        var orderId = await CreateOrder();
        _silo.Orders.FailUpdates = true;

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            ConfirmHandler().Handle(new ConfirmOrderCommand(orderId), Ct));
        _silo.Orders.FailUpdates = false;

        // The failed change must not survive in grain memory: confirming again succeeds instead of reporting NotDraft.
        AssertSuccess(await ConfirmHandler().Handle(new ConfirmOrderCommand(orderId), Ct));
        Assert.Equal(OrderStatus.Confirmed, _silo.Orders.Get(orderId)!.Status);
    }

    [Fact]
    public async Task AddItem_StorageFailsWithCallsQueued_FailedChangeDoesNotLeakIntoQueuedCall()
    {
        var orderId = await CreateOrder();
        _silo.Orders.FailNextUpdates(1);

        // Both calls sit in the grain's mailbox; whichever runs first fails after a delay while the other waits behind it.
        var threw = await Task.WhenAll(Enumerable.Range(0, 2).Select(async _ =>
        {
            try
            {
                AssertSuccess(await AddItemHandler().Handle(new AddOrderItemCommand(orderId, ProductId, 1), Ct));
                return false;
            }
            catch (InvalidOperationException)
            {
                return true;
            }
        }));

        Assert.Equal(1, threw.Count(failed => failed));
        // Initial 1 + only the call that succeeded; a leaked change from the failed call would make it 3.
        Assert.Equal(2, Assert.Single(_silo.Orders.Get(orderId)!.Items).Quantity);
    }

    [Fact]
    public async Task Create_ExistingOrderId_ReturnsAlreadyExists()
    {
        var orderId = await CreateOrder();

        var error = await _silo.Grains.GetGrain<IOrderGrain>(orderId).Create(CustomerId, [], Ct);

        Assert.Equal("Order.AlreadyExists", error?.Code);
    }
}
