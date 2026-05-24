namespace TurboEISCP.Commands;

public sealed record RawOnkyoCommand(string Code, string Parameter) : IOnkyoCommand;
