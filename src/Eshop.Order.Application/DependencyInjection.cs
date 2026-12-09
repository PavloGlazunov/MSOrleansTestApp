using Eshop.Core.Messaging;
using Mapster;
using Microsoft.Extensions.DependencyInjection;

namespace Eshop.Order.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddOrderApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;
        TypeAdapterConfig.GlobalSettings.Scan(assembly);
        return services.AddHandlers(assembly);
    }
}
