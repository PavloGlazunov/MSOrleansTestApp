namespace Eshop.Core.Domain;

public interface IEvent
{
    Guid Id { get; }
    DateTimeOffset OccurredOn { get; }
}
