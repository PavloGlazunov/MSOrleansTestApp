using Eshop.Core.Domain;

namespace Eshop.Customer.Domain;

public sealed record CustomerEmailChanged(Guid CustomerId, string Email) : DomainEvent;
