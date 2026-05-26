using Microsoft.Extensions.DependencyInjection;
using TurboEISCP.Connection;

namespace Microsoft.Extensions.DependencyInjection;

public static class TurboEISCPServiceCollectionExtensions
{
    public static IServiceCollection AddTurboEISCP(this IServiceCollection services)
    {
        services.AddSingleton<IEiscpClientFactory>(sp =>
        {
            var system = sp.GetRequiredService<Akka.Actor.ActorSystem>();
            return new EiscpClientFactory(system);
        });

        return services;
    }
}
