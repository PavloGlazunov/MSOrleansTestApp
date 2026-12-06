using Eshop.Core.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace Eshop.Core.Messaging;

/// <summary>Calls every registered <see cref="IEventHandler{TEvent}"/> for each event, in order.</summary>
public sealed class EventPublisher(IServiceProvider services) : IEventPublisher
{
    public async Task Publish(IEnumerable<IEvent> events, CancellationToken cancellationToken)
    {
        foreach (var @event in events)
        {
            var handlerType = typeof(IEventHandler<>).MakeGenericType(@event.GetType());
            var handle = handlerType.GetMethod(nameof(IEventHandler<IEvent>.Handle))!;

            foreach (var handler in services.GetServices(handlerType))
            {
                await (Task)handle.Invoke(handler, [@event, cancellationToken])!;
            }
        }
    }
}
