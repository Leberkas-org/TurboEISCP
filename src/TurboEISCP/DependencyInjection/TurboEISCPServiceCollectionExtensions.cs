using Microsoft.Extensions.DependencyInjection;
using TurboEISCP.Connection;

namespace Microsoft.Extensions.DependencyInjection;

public static class TurboEISCPServiceCollectionExtensions
{
    public static IServiceCollection AddTurboEISCP(this IServiceCollection services)
    {
        services.AddSingleton<IOnkyoClientFactory>(sp =>
        {
            var system = sp.GetRequiredService<Akka.Actor.ActorSystem>();
            return new OnkyoClientFactory(system);
        });

        return services;
    }
}
