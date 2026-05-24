using Akka.Actor;
using TurboEISCP.Discovery;

namespace TurboEISCP.Connection;

public sealed class OnkyoClientFactory : IOnkyoClientFactory
{
    private readonly ActorSystem _system;

    public OnkyoClientFactory(ActorSystem system)
    {
        _system = system;
    }

    public async Task<IReadOnlyList<OnkyoEndpoint>> DiscoverAsync(
        TimeSpan timeout,
        CancellationToken ct = default)
    {
        return await EiscpDiscovery.DiscoverAsync(timeout, ct);
    }

    public Task<IOnkyoConnection> ConnectAsync(
        OnkyoEndpoint endpoint,
        CancellationToken ct = default)
    {
        var connection = OnkyoConnection.Create(_system, endpoint);
        return Task.FromResult(connection);
    }
}
