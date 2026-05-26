using System.Threading.Channels;
using Akka.Actor;
using TurboEISCP.Commands;
using TurboEISCP.Discovery;
using TurboEISCP.Events;

namespace TurboEISCP.Connection;

public sealed class OnkyoClientFactory : IOnkyoClientFactory
{
    private readonly ActorSystem _system;

    public OnkyoClientFactory(ActorSystem system)
    {
        _system = system;
    }

    public Task<IReadOnlyList<OnkyoEndpoint>> DiscoverAsync(
        TimeSpan timeout,
        CancellationToken ct = default)
    {
        return EiscpDiscovery.DiscoverAsync(timeout, ct);
    }

    public IOnkyoConnection Connect(OnkyoEndpoint endpoint)
    {
        var commandChannel = Channel.CreateBounded<IOnkyoCommand>(64);
        var eventChannel = Channel.CreateBounded<IOnkyoEvent>(256);
        var logChannel = Channel.CreateBounded<MessageLog>(1024);

        var streamOwner = _system.ActorOf(
            StreamOwnerActor.Props(endpoint, commandChannel.Reader, eventChannel.Writer, logChannel.Writer),
            $"eiscp-{endpoint.Address}-{endpoint.Port}");

        return new OnkyoConnection(endpoint, streamOwner, commandChannel, eventChannel.Reader, logChannel.Reader);
    }
}
