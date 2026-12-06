namespace Eshop.Core.Domain;

public interface IAggregateRoot : IEntity
{
    IReadOnlyList<IEvent> DequeueEvents();
}
