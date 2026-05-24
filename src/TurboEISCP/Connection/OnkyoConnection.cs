using Akka;
using Akka.Actor;
using Akka.IO;
using Akka.Streams;
using Akka.Streams.Dsl;
using TurboEISCP.Commands;
using TurboEISCP.Events;
using TurboEISCP.Framing;

namespace TurboEISCP.Connection;

internal sealed class OnkyoConnection : IOnkyoConnection
{
    private readonly IActorRef _streamOwner;

    public OnkyoEndpoint Endpoint { get; }
    public Source<IOnkyoEvent, NotUsed> Events { get; }

    private OnkyoConnection(
        OnkyoEndpoint endpoint,
        IActorRef streamOwner,
        Source<IOnkyoEvent, NotUsed> events)
    {
        Endpoint = endpoint;
        _streamOwner = streamOwner;
        Events = events;
    }

    public void Send(IOnkyoCommand command) => _streamOwner.Tell(command);

    public async ValueTask DisposeAsync()
    {
        await _streamOwner.GracefulStop(TimeSpan.FromSeconds(5));
    }

    internal static IOnkyoConnection Create(ActorSystem system, OnkyoEndpoint endpoint)
    {
        var materializer = system.Materializer();
        var terminatorTcs = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);

        var decoder = EiscpDecoder.Create(terminatorTcs);
        var encoder = EiscpEncoder.Create(endpoint.TerminatorOverride, terminatorTcs);

        var tcpFlow = system.TcpStream().OutgoingConnection(
            endpoint.Address.ToString(), endpoint.Port);

        var outbound = Flow.Create<IOnkyoCommand>()
            .Select(cmd => new OnkyoMessage(cmd.Code, cmd.Parameter))
            .Via(encoder);

        var inbound = decoder.Select(OnkyoEventParser.Parse);

        var codec = BidiFlow.FromFlowsMat(outbound, inbound, Keep.None);
        var protocolFlow = codec.Join(tcpFlow);

        var (queue, eventSource) = Source.Queue<IOnkyoCommand>(64, OverflowStrategy.DropHead)
            .Via(protocolFlow)
            .ToMaterialized(BroadcastHub.Sink<IOnkyoEvent>(bufferSize: 256), Keep.Both)
            .Run(materializer);

        var streamOwner = system.ActorOf(
            StreamOwnerActor.Props(queue),
            $"eiscp-{endpoint.Address}-{endpoint.Port}");

        return new OnkyoConnection(endpoint, streamOwner, eventSource);
    }
}
