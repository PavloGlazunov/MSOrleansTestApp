using Eshop.Order.Domain;
using static Eshop.UnitTests.TestData;

namespace Eshop.UnitTests.Domain;

public class OrderTests
{
    private readonly Order.Domain.Order _order = Order.Domain.Order.Create(Guid.NewGuid());

    [Fact]
    public void Create_RaisesOrderCreated()
    {
        var created = Assert.IsType<OrderCreated>(Assert.Single(_order.DequeueEvents()));
        Assert.Equal(_order.Id, created.OrderId);
        Assert.Equal(OrderStatus.Draft, _order.Status);
    }

    [Fact]
    public void AddItem_SameProductTwice_MergesQuantityAndComputesTotal()
    {
        var productId = Guid.NewGuid();

        AssertSuccess(_order.AddItem(productId, Usd(2.5m), 2));
        AssertSuccess(_order.AddItem(productId, Usd(2.5m), 3));

        var item = Assert.Single(_order.Items);
        Assert.Equal(5, item.Quantity);
        Assert.Equal(12.5m, _order.Total);
        Assert.Equal("USD", _order.Currency);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AddItem_NonPositiveQuantity_ReturnsValidationError(int quantity) =>
        AssertError(_order.AddItem(Guid.NewGuid(), Usd(1), quantity), "Order.InvalidQuantity");

    [Fact]
    public void AddItem_DifferentCurrency_ReturnsConflict()
    {
        _order.AddItem(Guid.NewGuid(), Usd(1), 1);
        var eur = Ok(Eshop.Core.Domain.Money.Create(1, "EUR"));

        AssertError(_order.AddItem(Guid.NewGuid(), eur, 1), "Order.CurrencyMismatch");
    }

    [Fact]
    public void RemoveItem_UnknownProduct_ReturnsNotFound() =>
        AssertError(_order.RemoveItem(Guid.NewGuid()), "Order.ItemNotFound");

    [Fact]
    public void RemoveItem_ExistingProduct_RemovesIt()
    {
        var productId = Guid.NewGuid();
        _order.AddItem(productId, Usd(1), 1);

        AssertSuccess(_order.RemoveItem(productId));
        Assert.Empty(_order.Items);
    }

    [Fact]
    public void Confirm_EmptyOrder_ReturnsConflict() =>
        AssertError(_order.Confirm(), "Order.Empty");

    [Fact]
    public void Confirm_DraftWithItems_ConfirmsAndRaisesEvent()
    {
        _order.AddItem(Guid.NewGuid(), Usd(4), 2);
        _order.DequeueEvents();

        AssertSuccess(_order.Confirm());

        Assert.Equal(OrderStatus.Confirmed, _order.Status);
        var confirmed = Assert.IsType<OrderConfirmed>(Assert.Single(_order.DequeueEvents()));
        Assert.Equal(8m, confirmed.Total);
    }

    [Fact]
    public void Changes_AfterConfirm_ReturnConflict()
    {
        _order.AddItem(Guid.NewGuid(), Usd(1), 1);
        _order.Confirm();

        AssertError(_order.AddItem(Guid.NewGuid(), Usd(1), 1), "Order.NotDraft");
        AssertError(_order.Confirm(), "Order.NotDraft");
    }

    [Fact]
    public void Cancel_Twice_ReturnsConflict()
    {
        AssertSuccess(_order.Cancel());
        AssertError(_order.Cancel(), "Order.AlreadyCancelled");
    }

    [Fact]
    public void DequeueEvents_ClearsEvents()
    {
        _order.DequeueEvents();
        Assert.Empty(_order.DequeueEvents());
    }
}
