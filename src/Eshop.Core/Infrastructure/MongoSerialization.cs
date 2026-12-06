using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Bson.Serialization.Serializers;

namespace Eshop.Core.Infrastructure;

/// <summary>
/// Global BSON settings. Conventions apply only to class maps built after registration,
/// so call <see cref="EnsureConfigured"/> before any <c>BsonClassMap.RegisterClassMap</c>.
/// </summary>
public static class MongoSerialization
{
    static MongoSerialization()
    {
        BsonSerializer.TryRegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
        BsonSerializer.TryRegisterSerializer(new DecimalSerializer(BsonType.Decimal128));

        var conventions = new ConventionPack
        {
            new IgnoreExtraElementsConvention(true),
            new EnumRepresentationConvention(BsonType.String)
        };
        ConventionRegistry.Register("Eshop", conventions, _ => true);
    }

    /// <summary>Idempotent: the static constructor runs once.</summary>
    public static void EnsureConfigured() { }
}
