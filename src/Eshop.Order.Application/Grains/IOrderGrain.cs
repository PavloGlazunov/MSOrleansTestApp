using Eshop.Core.Results;

namespace Eshop.Order.Application.Grains;

/// <summary>
/// One grain per order id; owns the aggregate and serializes all its mutations.
/// Every method returns <c>null</c> on success or the domain <see cref="Error"/>: the <c>Result</c> union does not cross the grain boundary.
/// </summary>
public interface IOrderGrain : IGrainWithGuidKey
{
    [Alias("Create")]
    Task<Error?> Create(Guid customerId, PricedOrderLine[] lines, CancellationToken cancellationToken);

    [Alias("AddItem")]
    Task<Error?> AddItem(PricedOrderLine line, CancellationToken cancellationToken);

    [Alias("RemoveItem")]
    Task<Error?> RemoveItem(Guid productId, CancellationToken cancellationToken);

    [Alias("Confirm")]
    Task<Error?> Confirm(CancellationToken cancellationToken);

    [Alias("Cancel")]
    Task<Error?> Cancel(CancellationToken cancellationToken);
}
