using Eshop.Core.Domain;
using Eshop.Core.Messaging;

namespace Eshop.UnitTests.Fakes;

internal sealed class RecordingEventPublisher : IEventPublisher
{
    public List<IEvent> Published { get; } = [];

    public Task Publish(IEnumerable<IEvent> events, CancellationToken cancellationToken)
    {
        Published.AddRange(events);
        return Task.CompletedTask;
    }
}
