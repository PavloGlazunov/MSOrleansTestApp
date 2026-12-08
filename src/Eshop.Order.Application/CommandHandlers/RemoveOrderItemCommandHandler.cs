using Eshop.Core.Messaging;
using Eshop.Core.Results;
using Eshop.Order.Application.Commands;
using Eshop.Order.Application.Grains;

namespace Eshop.Order.Application.CommandHandlers;

public sealed class RemoveOrderItemCommandHandler(IGrainFactory grains) : ICommandHandler<RemoveOrderItemCommand>
{
    public async Task<Result> Handle(RemoveOrderItemCommand command, CancellationToken cancellationToken) =>
        (await grains.GetGrain<IOrderGrain>(command.OrderId).RemoveItem(command.ProductId, cancellationToken)).ToResult();
}
