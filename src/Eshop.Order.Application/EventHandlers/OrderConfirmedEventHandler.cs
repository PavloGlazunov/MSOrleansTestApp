using Eshop.Core.Messaging;
using Eshop.Order.Domain;
using Microsoft.Extensions.Logging;

namespace Eshop.Order.Application.EventHandlers;

public sealed class OrderConfirmedEventHandler(ILogger<OrderConfirmedEventHandler> logger) : IEventHandler<OrderConfirmed>
{
    public Task Handle(OrderConfirmed @event, CancellationToken cancellationToken)
    {
        logger.LogInformation("Order {OrderId} confirmed: {Total} {Currency}", @event.OrderId, @event.Total, @event.Currency);
        return Task.CompletedTask;
    }
}
