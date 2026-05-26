namespace TurboEISCP.Events;

public interface IEiscpEvent
{
    string Code { get; }
    string Parameter { get; }
}
