using Akka.Actor;
using Akka.Streams;
using Akka.Streams.Dsl;
using TurboEISCP.Commands;

namespace TurboEISCP.Connection;

internal sealed class StreamOwnerActor : ReceiveActor
{
    private readonly ISourceQueueWithComplete<IOnkyoCommand> _queue;

    public static Props Props(ISourceQueueWithComplete<IOnkyoCommand> queue) =>
        Akka.Actor.Props.Create(() => new StreamOwnerActor(queue));

    private StreamOwnerActor(ISourceQueueWithComplete<IOnkyoCommand> queue)
    {
        _queue = queue;

        Receive<IOnkyoCommand>(cmd => _queue.OfferAsync(cmd));
        Receive<StreamCompleted>(_ => Context.Stop(Self));
    }

    protected override void PreStart()
    {
        var self = Self;
        _queue.WatchCompletionAsync()
            .ContinueWith(_ => new StreamCompleted())
            .PipeTo(self);
    }

    protected override void PostStop()
    {
        _queue.Complete();
    }

    private sealed record StreamCompleted;
}
