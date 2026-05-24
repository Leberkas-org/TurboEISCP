namespace TurboEISCP.Events;

public interface IOnkyoEvent
{
    string Code { get; }
    string Parameter { get; }
}
