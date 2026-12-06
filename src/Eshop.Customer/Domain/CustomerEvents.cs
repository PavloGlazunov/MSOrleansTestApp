using Eshop.Core.Domain;

namespace Eshop.Customer.Domain;

public sealed record CustomerRegistered(Guid CustomerId, string Email) : DomainEvent;

public sealed record CustomerEmailChanged(Guid CustomerId, string Email) : DomainEvent;
