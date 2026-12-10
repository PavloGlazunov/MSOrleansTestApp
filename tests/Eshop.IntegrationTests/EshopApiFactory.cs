using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using MongoDB.Driver;
using Testcontainers.MongoDb;

[assembly: AssemblyFixture(typeof(Eshop.IntegrationTests.EshopApiFactory))]

namespace Eshop.IntegrationTests;

/// <summary>
/// Hosts the real API in memory against a MongoDB container. One container for the whole test run;
/// tests isolate themselves with unique data instead of cleaning the database.
/// Needs a Docker-compatible engine (Docker or Podman exposing the docker_engine pipe / DOCKER_HOST).
/// </summary>
public sealed class EshopApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MongoDbContainer _mongo = new MongoDbBuilder("mongo:8").Build();

    private const string ConnectionStringVar = "ConnectionStrings__eshop";
    private string? _previousConnectionString;

    public async ValueTask InitializeAsync()
    {
        await _mongo.StartAsync();
        _previousConnectionString = Environment.GetEnvironmentVariable(ConnectionStringVar);
        // Aspire's AddMongoDBClient reads the connection string eagerly, before UseSetting values reach configuration: use an env var.
        var url = new MongoUrlBuilder(_mongo.GetConnectionString()) { DatabaseName = "EShopTests", AuthenticationSource = "admin" };
        // MongoUrlBuilder.ToString() redacts credentials; the MongoUrl keeps the real URL.
        Environment.SetEnvironmentVariable(ConnectionStringVar, url.ToMongoUrl().Url);
        // Build the host once here: lazy creation is not thread-safe and test classes run in parallel.
        _ = Server;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Own silo ports so tests don't clash with a locally running API (defaults 11111/30000).
        builder.UseSetting("Orleans:SiloPort", "21111");
        builder.UseSetting("Orleans:GatewayPort", "31000");
        builder.UseSetting("Logging:LogLevel:Default", "Warning");
        builder.UseSetting("Logging:LogLevel:Microsoft.AspNetCore.HttpsPolicy", "Error");
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        Environment.SetEnvironmentVariable(ConnectionStringVar, _previousConnectionString);
        await _mongo.DisposeAsync();
    }
}
