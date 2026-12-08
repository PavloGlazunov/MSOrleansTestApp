using Eshop.Core.Domain;
using Eshop.Core.Results;

namespace Eshop.Order.Domain;

public sealed class Order : AggregateRoot
{
    // Not readonly: MongoDB maps and sets this field directly (see OrderMongoMap).
    private List<OrderItem> _items = [];

    public Guid CustomerId { get; private set; }
    public OrderStatus Status { get; private set; }

    public IReadOnlyList<OrderItem> Items => _items;
    public decimal Total => _items.Sum(item => item.UnitPrice.Amount * item.Quantity);
    public string? Currency => _items.Count > 0 ? _items[0].UnitPrice.Currency : null;

    private Order() { }

    public static Order Create(Guid customerId) => Create(Guid.NewGuid(), customerId);

    public static Order Create(Guid id, Guid customerId)
    {
        var order = new Order { Id = id, CustomerId = customerId, Status = OrderStatus.Draft };
        order.Raise(new OrderCreated(order.Id, customerId));
        return order;
    }

    public Result AddItem(Guid productId, Money unitPrice, int quantity)
    {
        if (quantity <= 0)
        {
            return OrderErrors.InvalidQuantity;
        }

        if (Status != OrderStatus.Draft)
        {
            return OrderErrors.NotDraft(Status);
        }

        if (Currency is { } currency && currency != unitPrice.Currency)
        {
            return OrderErrors.CurrencyMismatch(currency, unitPrice.Currency);
        }

        var existing = _items.Find(item => item.ProductId == productId);
        if (existing is null)
        {
            _items.Add(new OrderItem(productId, unitPrice, quantity));
        }
        else
        {
            existing.Increase(quantity);
        }

        return Result.Ok;
    }

    public Result RemoveItem(Guid productId)
    {
        if (Status != OrderStatus.Draft)
        {
            return OrderErrors.NotDraft(Status);
        }

        return _items.RemoveAll(item => item.ProductId == productId) > 0
            ? Result.Ok
            : OrderErrors.ItemNotFound(productId);
    }

    public Result Confirm()
    {
        if (Status != OrderStatus.Draft)
        {
            return OrderErrors.NotDraft(Status);
        }

        if (_items.Count == 0)
        {
            return OrderErrors.Empty;
        }

        Status = OrderStatus.Confirmed;
        Raise(new OrderConfirmed(Id, Total, Currency!));
        return Result.Ok;
    }

    public Result Cancel()
    {
        if (Status == OrderStatus.Cancelled)
        {
            return OrderErrors.AlreadyCancelled;
        }

        Status = OrderStatus.Cancelled;
        Raise(new OrderCancelled(Id));
        return Result.Ok;
    }
}
