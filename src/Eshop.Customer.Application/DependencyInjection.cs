using Eshop.Core.Messaging;
using Mapster;
using Microsoft.Extensions.DependencyInjection;

namespace Eshop.Customer.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddCustomerApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;
        TypeAdapterConfig.GlobalSettings.Scan(assembly);
        return services.AddHandlers(assembly);
    }
}
