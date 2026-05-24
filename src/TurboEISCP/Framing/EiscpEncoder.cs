using Akka;
using Akka.IO;
using Akka.Streams.Dsl;

namespace TurboEISCP.Framing;

internal static class EiscpEncoder
{
    public static Flow<OnkyoMessage, ByteString, NotUsed> Create(
        string? terminatorOverride = null,
        TaskCompletionSource<string>? terminatorDetected = null)
    {
        return Flow.Create<OnkyoMessage>()
            .Select(msg =>
            {
                var terminator = terminatorOverride
                                 ?? (terminatorDetected?.Task is { IsCompleted: true }
                                     ? terminatorDetected.Task.Result
                                     : EiscpFrame.DefaultTerminator);

                return EiscpFrame.Encode(msg, terminator);
            });
    }
}
