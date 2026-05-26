namespace TurboEISCP.Events;

public sealed record RawEiscpEvent(string Code, string Parameter) : IEiscpEvent;
