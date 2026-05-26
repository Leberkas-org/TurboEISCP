using System.Threading.Channels;
using Akka.Actor;
using TurboEISCP.Commands;
using TurboEISCP.Discovery;
using TurboEISCP.Events;

namespace TurboEISCP.Connection;

public sealed class EiscpClientFactory : IEiscpClientFactory
{
    private readonly ActorSystem _system;

    public EiscpClientFactory(ActorSystem system)
    {
        _system = system;
    }

    public Task<IReadOnlyList<EiscpEndpoint>> DiscoverAsync(
        TimeSpan timeout,
        CancellationToken ct = default)
    {
        return EiscpDiscovery.DiscoverAsync(timeout, ct);
    }

    public IEiscpConnection Connect(EiscpEndpoint endpoint)
    {
        var commandChannel = Channel.CreateBounded<IEiscpCommand>(64);
        var eventChannel = Channel.CreateBounded<IEiscpEvent>(256);

        var streamOwner = _system.ActorOf(
            StreamOwnerActor.Props(endpoint, commandChannel.Reader, eventChannel.Writer),
            $"eiscp-{endpoint.Address}-{endpoint.Port}");

        return new EiscpConnection(endpoint, streamOwner, commandChannel, eventChannel.Reader);
    }
}
