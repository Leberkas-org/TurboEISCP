using TurboEISCP.Commands;

namespace TurboEISCP.Connection;

internal static class Reconnect
{
    public static readonly IOnkyoCommand[] InitialStateQueries =
    [
        new RawOnkyoCommand("PWR", "QSTN"),
        new RawOnkyoCommand("MVL", "QSTN"),
        new RawOnkyoCommand("AMT", "QSTN"),
        new RawOnkyoCommand("SLI", "QSTN"),
        new RawOnkyoCommand("LMD", "QSTN"),
    ];
}
