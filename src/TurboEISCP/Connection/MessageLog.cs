namespace TurboEISCP.Connection;

public enum MessageDirection { Sent, Received }

public sealed record MessageLog(
    DateTime Timestamp,
    MessageDirection Direction,
    string Code,
    string Parameter);
