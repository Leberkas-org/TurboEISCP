namespace TurboEISCP.Events;

public sealed record RawOnkyoEvent(string Code, string Parameter) : IOnkyoEvent;
