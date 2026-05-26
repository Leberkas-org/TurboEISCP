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
        ChannelWriter<IOnkyoEvent> eventWriter,
        ChannelWriter<MessageLog>? logWriter = null) =>
        Akka.Actor.Props.Create(() => new StreamOwnerActor(endpoint, commandReader, eventWriter, logWriter));

    public StreamOwnerActor(
        OnkyoEndpoint endpoint,
        ChannelReader<IOnkyoCommand> commandReader,
        ChannelWriter<IOnkyoEvent> eventWriter,
        ChannelWriter<MessageLog>? logWriter)
    {
        var terminatorTcs = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);

        var decoder = EiscpDecoder.Create(terminatorTcs);
        var encoder = EiscpEncoder.Create(endpoint.TerminatorOverride, terminatorTcs);

        var tcpFlow = Context.System.TcpStream().OutgoingConnection(
            endpoint.Address.ToString(), endpoint.Port);

        var outbound = Flow.Create<IOnkyoCommand>()
            .Select(cmd =>
            {
                logWriter?.TryWrite(new MessageLog(DateTime.Now, MessageDirection.Sent, cmd.Code, cmd.Parameter));
                return new OnkyoMessage(cmd.Code, cmd.Parameter);
            })
            .Via(encoder);

        var inbound = decoder.Select(msg =>
        {
            var evt = OnkyoEventParser.Parse(msg);
            logWriter?.TryWrite(new MessageLog(DateTime.Now, MessageDirection.Received, evt.Code, evt.Parameter));
            return evt;
        });

        var codec = BidiFlow.FromFlowsMat(outbound, inbound, Keep.None);
        var protocolFlow = codec.Join(tcpFlow);

        ChannelSource.FromReader(commandReader)
            .Via(protocolFlow)
            .RunWith(ChannelSink.FromWriter<IOnkyoEvent>(eventWriter, isOwner: true), Context.Materializer());
    }
}
