using Eshop.Core.Messaging;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Eshop.Core.Infrastructure;

public static class DependencyInjection
{
    /// <summary>MongoDB persistence and event publishing. The host registers <see cref="IMongoDatabase"/> (e.g. Aspire's <c>AddMongoDBClient</c>).</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        MongoSerialization.EnsureConfigured();

        services.AddSingleton(typeof(IRepository<>), typeof(MongoRepository<>));
        services.AddScoped<IEventPublisher, EventPublisher>();

        return services;
    }
}
