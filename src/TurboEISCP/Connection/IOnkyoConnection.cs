using Akka;
using Akka.Streams.Dsl;
using TurboEISCP.Commands;
using TurboEISCP.Events;

namespace TurboEISCP.Connection;

public interface IOnkyoConnection : IAsyncDisposable
{
    OnkyoEndpoint Endpoint { get; }

    Sink<IOnkyoCommand, NotUsed> Commands { get; }

    Source<IOnkyoEvent, NotUsed> Events { get; }
}
