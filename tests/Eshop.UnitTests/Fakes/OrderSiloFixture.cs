using Eshop.Core.Infrastructure;
using Eshop.Core.Messaging;
using Eshop.Order.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Orleans.Hosting;
using Orleans.TestingHost;

namespace Eshop.UnitTests.Fakes;

/// <summary>One in-process silo per test class; its grains use the fake repository and publisher exposed here.</summary>
public sealed class OrderSiloFixture : IAsyncLifetime
{
    private InProcessTestCluster? _cluster;

    internal SnapshotOrderRepository Orders { get; } = new();
    internal RecordingEventPublisher Publisher { get; } = new();

    public IGrainFactory Grains => _cluster!.Client;

    public async ValueTask InitializeAsync()
    {
        // Registers the Order BSON class map used by the snapshot repository.
        new ServiceCollection().AddOrderInfrastructure().AddInfrastructure();

        var builder = new InProcessTestClusterBuilder(1);
        builder.ConfigureSilo((_, silo) => silo.ConfigureServices(services =>
        {
            services.AddSingleton<IRepository<Order.Domain.Order>>(Orders);
            services.AddSingleton<IEventPublisher>(Publisher);
        }));

        _cluster = builder.Build();
        await _cluster.DeployAsync();
    }

    public async ValueTask DisposeAsync()
    {
        if (_cluster is not null)
        {
            await _cluster.DisposeAsync();
        }
    }
}
