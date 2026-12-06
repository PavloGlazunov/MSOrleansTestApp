using Eshop.Core.Domain;

namespace Eshop.Core.Messaging;

public interface IEventHandler<in TEvent>
    where TEvent : IEvent
{
    Task Handle(TEvent @event, CancellationToken cancellationToken);
}

public interface IEventPublisher
{
    Task Publish(IEnumerable<IEvent> events, CancellationToken cancellationToken);
}
