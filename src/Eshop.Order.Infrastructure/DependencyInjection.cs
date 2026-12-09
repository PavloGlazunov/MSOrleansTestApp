using Eshop.Order.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace Eshop.Order.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Order persistence mapping. The grain and the serializer converter are discovered by the Orleans silo itself.</summary>
    public static IServiceCollection AddOrderInfrastructure(this IServiceCollection services)
    {
        OrderMongoMap.Register();
        return services;
    }
}
