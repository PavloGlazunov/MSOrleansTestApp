using Eshop.Core.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Eshop.Core.Infrastructure;

public static class DependencyInjection
{
    /// <summary>MongoDB persistence and event publishing. Expects <see cref="MongoDbOptions"/> to be configured.</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        MongoSerialization.EnsureConfigured();

        services.AddSingleton<IMongoClient>(sp => new MongoClient(sp.GetRequiredService<IOptions<MongoDbOptions>>().Value.ConnectionString));
        services.AddSingleton(sp => sp.GetRequiredService<IMongoClient>()
            .GetDatabase(sp.GetRequiredService<IOptions<MongoDbOptions>>().Value.DatabaseName));
        services.AddSingleton(typeof(IRepository<>), typeof(MongoRepository<>));
        services.AddScoped<IEventPublisher, EventPublisher>();

        return services;
    }
}
