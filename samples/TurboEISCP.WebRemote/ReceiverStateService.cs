using Akka.Actor;
using TurboEISCP.Connection;

namespace TurboEISCP.WebRemote;

public sealed class ReceiverStateService
{
    private readonly IActorRef _actor;
    private readonly IOnkyoClientFactory _factory;

    public ReceiverStateActor.ReceiverState Current { get; private set; } =
        new(false, false, 0, false, "", null);

    public event Action? StateChanged;

    public ReceiverStateService(ActorSystem system, IOnkyoClientFactory factory)
    {
        _factory = factory;
        _actor = system.ActorOf(ReceiverStateActor.Props(factory), "receiver-state");
        _actor.Tell(new ReceiverStateActor.Subscribe(OnStateChanged));
    }

    private void OnStateChanged(ReceiverStateActor.ReceiverState state)
    {
        Current = state;
        StateChanged?.Invoke();
    }

    public Task<IReadOnlyList<OnkyoEndpoint>> DiscoverAsync(CancellationToken ct = default) =>
        _factory.DiscoverAsync(TimeSpan.FromSeconds(3), ct);

    public void Connect(OnkyoEndpoint endpoint) =>
        _actor.Tell(new ReceiverStateActor.ConnectTo(endpoint));

    public void Disconnect() =>
        _actor.Tell(new ReceiverStateActor.Disconnect());

    public void SetPower(bool on) =>
        _actor.Tell(new ReceiverStateActor.SetPower(on));

    public void SetVolume(int level) =>
        _actor.Tell(new ReceiverStateActor.SetVolume(level));

    public void SetMute(bool muted) =>
        _actor.Tell(new ReceiverStateActor.SetMute(muted));

    public void SetInput(string code) =>
        _actor.Tell(new ReceiverStateActor.SetInput(code));

    public void SendRaw(string code, string parameter) =>
        _actor.Tell(new ReceiverStateActor.SendRaw(code, parameter));
}
