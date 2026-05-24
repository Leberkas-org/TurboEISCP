namespace TurboEISCP.Commands;

public interface IOnkyoCommand
{
    string Code { get; }
    string Parameter { get; }
}
