namespace TurboEISCP.Commands;

public sealed record RawEiscpCommand(string Code, string Parameter) : IEiscpCommand;
