namespace Eshop.Core.Domain;

public abstract class AggregateRoot : IAggregateRoot
{
    private readonly List<IEvent> _events = [];

    public Guid Id { get; protected set; }

    protected void Raise(IEvent @event) => _events.Add(@event);

    /// <summary>Returns raised events and clears them, so each event is published once.</summary>
    public IReadOnlyList<IEvent> DequeueEvents()
    {
        var events = _events.ToArray();
        _events.Clear();
        return events;
    }
}
