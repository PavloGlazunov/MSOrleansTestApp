using Eshop.Core.Infrastructure;
using Eshop.Core.Messaging;
using Eshop.Core.Results;
using Eshop.Order.Application.Commands;
using Eshop.Order.Domain;

namespace Eshop.Order.Application.CommandHandlers;

public sealed class RemoveOrderItemCommandHandler(IRepository<Domain.Order> orders, IEventPublisher publisher)
    : ICommandHandler<RemoveOrderItemCommand>
{
    public async Task<Result> Handle(RemoveOrderItemCommand command, CancellationToken cancellationToken)
    {
        if (await orders.FindById(command.OrderId, cancellationToken) is not { } order)
        {
            return OrderErrors.NotFound(command.OrderId);
        }

        if (order.RemoveItem(command.ProductId) is Error error)
        {
            return error;
        }

        await orders.Update(order, cancellationToken);
        await publisher.Publish(order.DequeueEvents(), cancellationToken);
        return Result.Ok;
    }
}
