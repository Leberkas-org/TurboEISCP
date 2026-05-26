namespace TurboEISCP.Commands;

public interface IEiscpCommand
{
    string Code { get; }
    string Parameter { get; }
}
