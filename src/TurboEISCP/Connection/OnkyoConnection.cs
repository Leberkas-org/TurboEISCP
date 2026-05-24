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
    private readonly UniqueKillSwitch _killSwitch;

    public OnkyoEndpoint Endpoint { get; }
    public Sink<IOnkyoCommand, NotUsed> Commands { get; }
    public Source<IOnkyoEvent, NotUsed> Events { get; }

    private OnkyoConnection(
        OnkyoEndpoint endpoint,
        Sink<IOnkyoCommand, NotUsed> commands,
        Source<IOnkyoEvent, NotUsed> events,
        UniqueKillSwitch killSwitch)
    {
        Endpoint = endpoint;
        Commands = commands;
        Events = events;
        _killSwitch = killSwitch;
    }

    public ValueTask DisposeAsync()
    {
        _killSwitch.Shutdown();
        return ValueTask.CompletedTask;
    }

    internal static IOnkyoConnection Create(
        ActorSystem system,
        OnkyoEndpoint endpoint)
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

        // MergeHub → KillSwitch → protocol → BroadcastHub
        // Keep.Both nests: outer = (left, right), left = (mergeHub, killSwitch)
        var mat = MergeHub.Source<IOnkyoCommand>(perProducerBufferSize: 16)
            .ViaMaterialized(KillSwitches.Single<IOnkyoCommand>(), Keep.Both)
            .Via(protocolFlow)
            .ToMaterialized(BroadcastHub.Sink<IOnkyoEvent>(bufferSize: 256), Keep.Both)
            .Run(materializer);

        var commandSink = mat.Item1.Item1;
        var killSwitch = mat.Item1.Item2;
        var eventSource = mat.Item2;

        return new OnkyoConnection(endpoint, commandSink, eventSource, killSwitch);
    }
}
