using Eshop.Core.Domain;

namespace Eshop.Order.Domain;

public sealed record OrderCreated(Guid OrderId, Guid CustomerId) : DomainEvent;
