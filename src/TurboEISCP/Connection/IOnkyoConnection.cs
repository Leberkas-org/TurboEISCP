using System.Threading.Channels;
using TurboEISCP.Commands;
using TurboEISCP.Events;

namespace TurboEISCP.Connection;

public interface IOnkyoConnection : IAsyncDisposable
{
    OnkyoEndpoint Endpoint { get; }

    ChannelWriter<IOnkyoCommand> Commands { get; }

    ChannelReader<IOnkyoEvent> Events { get; }

    ChannelReader<MessageLog> Log { get; }
}
