using Eshop.Core.Messaging;
using Eshop.Core.Results;
using Eshop.Order.Application.Commands;
using Eshop.Order.Application.Grains;

namespace Eshop.Order.Application.CommandHandlers;

public sealed class CancelOrderCommandHandler(IGrainFactory grains) : ICommandHandler<CancelOrderCommand>
{
    public async Task<Result> Handle(CancelOrderCommand command, CancellationToken cancellationToken) =>
        (await grains.GetGrain<IOrderGrain>(command.OrderId).Cancel(cancellationToken)).ToResult();
}
