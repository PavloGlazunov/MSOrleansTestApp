using Eshop.Core.Domain;

namespace Eshop.Order.Domain;

public sealed class OrderItem : IEntity
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public Money UnitPrice { get; private set; } = null!;
    public int Quantity { get; private set; }

    private OrderItem() { }

    internal OrderItem(Guid productId, Money unitPrice, int quantity)
    {
        Id = Guid.NewGuid();
        ProductId = productId;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }

    internal void Increase(int quantity) => Quantity += quantity;
}
