using Akka;
using Akka.Streams.Dsl;
using TurboEISCP.Commands;
using TurboEISCP.Events;

namespace TurboEISCP.Connection;

public interface IOnkyoConnection : IAsyncDisposable
{
    OnkyoEndpoint Endpoint { get; }

    void Send(IOnkyoCommand command);

    Source<IOnkyoEvent, NotUsed> Events { get; }
}
