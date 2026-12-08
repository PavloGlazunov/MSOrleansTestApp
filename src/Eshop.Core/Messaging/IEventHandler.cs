using Eshop.Core.Domain;

namespace Eshop.Core.Messaging;

public interface IEventHandler<in TEvent>
    where TEvent : IEvent
{
    Task Handle(TEvent @event, CancellationToken cancellationToken);
}
