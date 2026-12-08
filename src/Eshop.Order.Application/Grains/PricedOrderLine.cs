namespace Eshop.Order.Application.Grains;

/// <summary>Order line with the catalog price resolved by the handler. Primitives only, so no serializer is needed for <c>Money</c>.</summary>
[GenerateSerializer, Immutable]
public sealed record PricedOrderLine(
    [property: Id(0)] Guid ProductId,
    [property: Id(1)] decimal UnitPrice,
    [property: Id(2)] string Currency,
    [property: Id(3)] int Quantity);
