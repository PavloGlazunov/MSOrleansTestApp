using Eshop.Core.Domain;
using Eshop.Core.Infrastructure;
using Eshop.Core.Messaging;
using Eshop.Core.Results;
using Eshop.Order.Application.Grains;
using Eshop.Order.Domain;

namespace Eshop.Order.Infrastructure.Grains;

public sealed class OrderGrain(IRepository<Domain.Order> orders, IEventPublisher publisher) : Grain, IOrderGrain
{
    private Domain.Order? _order;

    // Set when a save failed: _order then holds a change the database never got and must be reloaded
    // before the next call (calls already queued in the mailbox still run on this activation).
    private bool _stale;

    public override async Task OnActivateAsync(CancellationToken cancellationToken) =>
        _order = await orders.FindById(this.GetPrimaryKey(), cancellationToken);

    public async Task<Error?> Create(Guid customerId, PricedOrderLine[] lines, CancellationToken cancellationToken)
    {
        if (_order is not null)
        {
            return OrderErrors.AlreadyExists(_order.Id);
        }

        var order = Domain.Order.Create(this.GetPrimaryKey(), customerId);

        foreach (var line in lines)
        {
            if (AddLine(order, line) is Error error)
            {
                return error;
            }
        }

        await orders.Add(order, cancellationToken);
        _order = order;
        await publisher.Publish(order.DequeueEvents(), cancellationToken);
        return null;
    }

    public Task<Error?> AddItem(PricedOrderLine line, CancellationToken cancellationToken) =>
        Mutate(order => AddLine(order, line), cancellationToken);

    public Task<Error?> RemoveItem(Guid productId, CancellationToken cancellationToken) =>
        Mutate(order => order.RemoveItem(productId), cancellationToken);

    public Task<Error?> Confirm(CancellationToken cancellationToken) =>
        Mutate(order => order.Confirm(), cancellationToken);

    public Task<Error?> Cancel(CancellationToken cancellationToken) =>
        Mutate(order => order.Cancel(), cancellationToken);

    private static Result AddLine(Domain.Order order, PricedOrderLine line)
    {
        if (Money.Create(line.UnitPrice, line.Currency).IsError(out var error, out var price))
        {
            return error;
        }

        return order.AddItem(line.ProductId, price, line.Quantity);
    }

    private async Task<Error?> Mutate(Func<Domain.Order, Result> change, CancellationToken cancellationToken)
    {
        if (_stale)
        {
            _order = await orders.FindById(this.GetPrimaryKey(), cancellationToken);
            _stale = false;
        }

        if (_order is null)
        {
            // Unknown id: don't keep an idle activation around for it.
            DeactivateOnIdle();
            return OrderErrors.NotFound(this.GetPrimaryKey());
        }

        // The domain validates before it mutates, so a returned error leaves the state untouched.
        if (change(_order) is Error error)
        {
            return error;
        }

        try
        {
            await orders.Update(_order, cancellationToken);
        }
        catch
        {
            // Memory is now ahead of the database; the next call reloads from storage.
            _stale = true;
            throw;
        }

        await publisher.Publish(_order.DequeueEvents(), cancellationToken);
        return null;
    }
}
