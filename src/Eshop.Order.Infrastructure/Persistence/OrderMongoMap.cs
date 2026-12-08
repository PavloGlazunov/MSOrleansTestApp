using Eshop.Core.Infrastructure;
using MongoDB.Bson.Serialization;

namespace Eshop.Order.Infrastructure.Persistence;

internal static class OrderMongoMap
{
    /// <summary>Order exposes items read-only, so the backing field is mapped explicitly.</summary>
    public static void Register()
    {
        MongoSerialization.EnsureConfigured();
        BsonClassMap.TryRegisterClassMap<Domain.Order>(map =>
        {
            map.AutoMap();
            map.MapField("_items").SetElementName("Items");
        });
    }
}
