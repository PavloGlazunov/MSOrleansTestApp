using Eshop.Core.Messaging;
using Eshop.Order.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace Eshop.UnitTests.Application;

public class EventPublisherTests
{
    [Fact]
    public async Task Publish_InvokesEveryRegisteredHandlerForEventType()
    {
        var provider = new ServiceCollection()
            .AddSingleton<CallLog>()
            .AddHandlers(typeof(EventPublisherTests).Assembly)
            .AddScoped<IEventPublisher, EventPublisher>()
            .BuildServiceProvider();
        var log = provider.GetRequiredService<CallLog>();
        var @event = new OrderCancelled(Guid.NewGuid());

        await provider.GetRequiredService<IEventPublisher>().Publish([@event, new OrderCreated(Guid.NewGuid(), Guid.NewGuid())], TestContext.Current.CancellationToken);

        Assert.Equal(["first", "second"], log.Calls);
    }

    public sealed class CallLog
    {
        public List<string> Calls { get; } = [];
    }

    public sealed class FirstHandler(CallLog log) : IEventHandler<OrderCancelled>
    {
        public Task Handle(OrderCancelled @event, CancellationToken cancellationToken)
        {
            log.Calls.Add("first");
            return Task.CompletedTask;
        }
    }

    public sealed class SecondHandler(CallLog log) : IEventHandler<OrderCancelled>
    {
        public Task Handle(OrderCancelled @event, CancellationToken cancellationToken)
        {
            log.Calls.Add("second");
            return Task.CompletedTask;
        }
    }
}
