using System.Threading.Channels;
using Akka.Actor;
using TurboEISCP.Commands;
using TurboEISCP.Events;

namespace TurboEISCP.Connection;

internal sealed class OnkyoConnection : IOnkyoConnection
{
    private readonly IActorRef _streamOwner;
    private readonly Channel<IOnkyoCommand> _commandChannel;

    public OnkyoEndpoint Endpoint { get; }
    public ChannelWriter<IOnkyoCommand> Commands => _commandChannel.Writer;
    public ChannelReader<IOnkyoEvent> Events { get; }

    internal OnkyoConnection(
        OnkyoEndpoint endpoint,
        IActorRef streamOwner,
        Channel<IOnkyoCommand> commandChannel,
        ChannelReader<IOnkyoEvent> eventReader)
    {
        Endpoint = endpoint;
        _streamOwner = streamOwner;
        _commandChannel = commandChannel;
        Events = eventReader;
    }

    public async ValueTask DisposeAsync()
    {
        _commandChannel.Writer.TryComplete();
        await _streamOwner.GracefulStop(TimeSpan.FromSeconds(5));
    }
}
