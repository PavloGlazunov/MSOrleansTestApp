using Eshop.Core.Domain;

namespace Eshop.Order.Domain;

public sealed record OrderCancelled(Guid OrderId) : DomainEvent;
