using Eshop.Core.Domain;

namespace Eshop.Order.Domain;

public sealed record OrderCreated(Guid OrderId, Guid CustomerId) : DomainEvent;

public sealed record OrderConfirmed(Guid OrderId, decimal Total, string Currency) : DomainEvent;

public sealed record OrderCancelled(Guid OrderId) : DomainEvent;
