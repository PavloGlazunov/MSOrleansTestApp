using Eshop.Core.Domain;

namespace Eshop.Core.Messaging;

public interface IEventPublisher
{
    Task Publish(IEnumerable<IEvent> events, CancellationToken cancellationToken);
}
