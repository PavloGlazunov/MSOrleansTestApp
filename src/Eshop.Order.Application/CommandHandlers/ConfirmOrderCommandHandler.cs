using Eshop.Core.Messaging;
using Eshop.Core.Results;
using Eshop.Order.Application.Commands;
using Eshop.Order.Application.Grains;

namespace Eshop.Order.Application.CommandHandlers;

public sealed class ConfirmOrderCommandHandler(IGrainFactory grains) : ICommandHandler<ConfirmOrderCommand>
{
    public async Task<Result> Handle(ConfirmOrderCommand command, CancellationToken cancellationToken) =>
        (await grains.GetGrain<IOrderGrain>(command.OrderId).Confirm(cancellationToken)).ToResult();
}
