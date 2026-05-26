using System.Threading.Channels;
using TurboEISCP.Commands;
using TurboEISCP.Events;

namespace TurboEISCP.Connection;

public interface IEiscpConnection : IAsyncDisposable
{
    EiscpEndpoint Endpoint { get; }

    ChannelWriter<IEiscpCommand> Commands { get; }

    ChannelReader<IEiscpEvent> Events { get; }
}
