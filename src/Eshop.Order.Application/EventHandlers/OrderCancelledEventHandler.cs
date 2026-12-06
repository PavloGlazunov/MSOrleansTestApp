using Eshop.Core.Messaging;
using Eshop.Order.Domain;
using Microsoft.Extensions.Logging;

namespace Eshop.Order.Application.EventHandlers;

public sealed class OrderCancelledEventHandler(ILogger<OrderCancelledEventHandler> logger) : IEventHandler<OrderCancelled>
{
    public Task Handle(OrderCancelled @event, CancellationToken cancellationToken)
    {
        logger.LogInformation("Order {OrderId} cancelled", @event.OrderId);
        return Task.CompletedTask;
    }
}
