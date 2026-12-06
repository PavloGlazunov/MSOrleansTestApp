namespace Eshop.Core.Domain;

public interface IEvent
{
    Guid Id { get; }
    DateTimeOffset OccurredOn { get; }
}

public abstract record DomainEvent : IEvent
{
    public Guid Id { get; } = Guid.NewGuid();
    public DateTimeOffset OccurredOn { get; } = DateTimeOffset.UtcNow;
}
