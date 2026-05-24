using Akka;
using Akka.Actor;
using Akka.Streams;
using Akka.Streams.Dsl;
using TurboEISCP.Commands;
using TurboEISCP.Connection;
using TurboEISCP.Events;

namespace TurboEISCP.RequestResponse;

public static class OnkyoConnectionExtensions
{
    public static async Task<IOnkyoEvent> SendAndAwaitAsync(
        this IOnkyoConnection connection,
        ActorSystem system,
        IOnkyoCommand command,
        Func<IOnkyoEvent, bool> match,
        TimeSpan timeout,
        CancellationToken ct = default)
    {
        var materializer = system.Materializer();
        var tcs = new TaskCompletionSource<IOnkyoEvent>(TaskCreationOptions.RunContinuationsAsynchronously);

        // Subscribe to events, complete when a matching event arrives
        var subscription = connection.Events
            .SelectMany(evt =>
            {
                if (match(evt))
                    tcs.TrySetResult(evt);
                return new[] { evt };
            })
            .To(Sink.Ignore<IOnkyoEvent>())
            .Run(materializer);

        // Send the command
        Source.Single(command)
            .RunWith(connection.Commands, materializer);

        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(timeout);

        await using (cts.Token.Register(() => tcs.TrySetCanceled(ct)))
        {
            try
            {
                return await tcs.Task.WaitAsync(timeout, ct);
            }
            catch (TimeoutException)
            {
                throw new TimeoutException(
                    $"No matching event received for {command.Code} within {timeout.TotalSeconds}s");
            }
        }
    }
}
