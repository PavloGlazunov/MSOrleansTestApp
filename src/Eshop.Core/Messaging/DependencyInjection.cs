using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Eshop.Core.Messaging;

public static class DependencyInjection
{
    private static readonly Type[] HandlerInterfaces =
    [
        typeof(IRequestHandler<,>),
        typeof(ICommandHandler<>),
        typeof(ICommandHandler<,>),
        typeof(IQueryHandler<,>),
        typeof(IEventHandler<>)
    ];

    /// <summary>Registers every handler in <paramref name="assembly"/> under each handler interface it implements.</summary>
    public static IServiceCollection AddHandlers(this IServiceCollection services, Assembly assembly)
    {
        var handlers = assembly.GetTypes().Where(type => type is { IsClass: true, IsAbstract: false });

        foreach (var handler in handlers)
        {
            var interfaces = handler.GetInterfaces()
                .Where(i => i.IsGenericType && HandlerInterfaces.Contains(i.GetGenericTypeDefinition()));

            foreach (var serviceType in interfaces)
            {
                services.AddScoped(serviceType, handler);
            }
        }

        return services;
    }
}
