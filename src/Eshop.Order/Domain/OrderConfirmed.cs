using Eshop.Core.Domain;

namespace Eshop.Order.Domain;

public sealed record OrderConfirmed(Guid OrderId, decimal Total, string Currency) : DomainEvent;
