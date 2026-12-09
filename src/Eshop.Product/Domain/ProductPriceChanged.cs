using Eshop.Core.Domain;

namespace Eshop.Product.Domain;

public sealed record ProductPriceChanged(Guid ProductId, Money OldPrice, Money NewPrice) : DomainEvent;
