using System.Threading.Channels;
using Akka;
using Akka.Actor;
using Akka.IO;
using Akka.Streams;
using Akka.Streams.Dsl;
using TurboEISCP.Commands;
using TurboEISCP.Events;
using TurboEISCP.Framing;

namespace TurboEISCP.Connection;

internal sealed class StreamOwnerActor : ReceiveActor
{
    public static Props Props(
        OnkyoEndpoint endpoint,
        ChannelReader<IOnkyoCommand> commandReader,
        ChannelWriter<IOnkyoEvent> eventWriter) =>
        Akka.Actor.Props.Create(() => new StreamOwnerActor(endpoint, commandReader, eventWriter));

    private StreamOwnerActor(
        OnkyoEndpoint endpoint,
        ChannelReader<IOnkyoCommand> commandReader,
        ChannelWriter<IOnkyoEvent> eventWriter)
    {
        var terminatorTcs = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);

        var decoder = EiscpDecoder.Create(terminatorTcs);
        var encoder = EiscpEncoder.Create(endpoint.TerminatorOverride, terminatorTcs);

        var tcpFlow = Context.System.TcpStream().OutgoingConnection(
            endpoint.Address.ToString(), endpoint.Port);

        var outbound = Flow.Create<IOnkyoCommand>()
            .Select(cmd => new OnkyoMessage(cmd.Code, cmd.Parameter))
            .Via(encoder);

        var inbound = decoder.Select(OnkyoEventParser.Parse);

        var codec = BidiFlow.FromFlowsMat(outbound, inbound, Keep.None);
        var protocolFlow = codec.Join(tcpFlow);

        ChannelSource.FromReader(commandReader)
            .Via(protocolFlow)
            .RunWith(ChannelSink.FromWriter<IOnkyoEvent>(eventWriter, isOwner: true), Context.Materializer());
    }
}
