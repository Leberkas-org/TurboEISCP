using Akka.Actor;
using Akka.Streams;
using Akka.Streams.Dsl;
using TurboEISCP.Commands;
using TurboEISCP.Connection;
using TurboEISCP.Events;

namespace TurboEISCP.WebRemote;

public sealed class ReceiverStateService : IAsyncDisposable
{
    private readonly ActorSystem _system;
    private readonly IOnkyoClientFactory _factory;
    private IOnkyoConnection? _connection;

    public bool IsConnected => _connection is not null;
    public bool IsPoweredOn { get; private set; }
    public int Volume { get; private set; }
    public bool IsMuted { get; private set; }
    public string Input { get; private set; } = "";
    public string? ConnectedModel { get; private set; }

    public event Action? StateChanged;

    public ReceiverStateService(ActorSystem system, IOnkyoClientFactory factory)
    {
        _system = system;
        _factory = factory;
    }

    public async Task<IReadOnlyList<OnkyoEndpoint>> DiscoverAsync(CancellationToken ct = default)
    {
        return await _factory.DiscoverAsync(TimeSpan.FromSeconds(3), ct);
    }

    public async Task ConnectAsync(OnkyoEndpoint endpoint, CancellationToken ct = default)
    {
        if (_connection is not null)
            await _connection.DisposeAsync();

        _connection = await _factory.ConnectAsync(endpoint, ct);
        ConnectedModel = endpoint.Model ?? endpoint.ToString();

        SubscribeToEvents();
        SendInitialQueries();
    }

    private void SubscribeToEvents()
    {
        if (_connection is null) return;

        _connection.Events
            .RunForeach(evt =>
            {
                switch (evt)
                {
                    case { Code: "PWR" }:
                        var wasOff = !IsPoweredOn;
                        IsPoweredOn = evt.Parameter == "01";
                        if (wasOff && IsPoweredOn)
                            SendInitialQueries();
                        break;
                    case { Code: "MVL" } when int.TryParse(evt.Parameter,
                        System.Globalization.NumberStyles.HexNumber,
                        System.Globalization.CultureInfo.InvariantCulture, out var vol):
                        Volume = vol;
                        break;
                    case { Code: "AMT" }:
                        IsMuted = evt.Parameter == "01";
                        break;
                    case { Code: "SLI" }:
                        Input = evt.Parameter;
                        break;
                }

                StateChanged?.Invoke();
            }, _system.Materializer());
    }

    private void SendInitialQueries()
    {
        _connection?.Send(new RawOnkyoCommand("PWR", "QSTN"));
        _connection?.Send(new RawOnkyoCommand("MVL", "QSTN"));
        _connection?.Send(new RawOnkyoCommand("AMT", "QSTN"));
        _connection?.Send(new RawOnkyoCommand("SLI", "QSTN"));
    }

    public void SetPower(bool on) =>
        _connection?.Send(new RawOnkyoCommand("PWR", on ? "01" : "00"));

    public void SetVolume(int level) =>
        _connection?.Send(new RawOnkyoCommand("MVL", level.ToString("X2")));

    public void SetMute(bool muted) =>
        _connection?.Send(new RawOnkyoCommand("AMT", muted ? "01" : "00"));

    public void SetInput(string inputCode) =>
        _connection?.Send(new RawOnkyoCommand("SLI", inputCode));

    public async Task DisconnectAsync()
    {
        if (_connection is not null)
            await _connection.DisposeAsync();

        _connection = null;
        ConnectedModel = null;
        IsPoweredOn = false;
        Volume = 0;
        IsMuted = false;
        Input = "";
        StateChanged?.Invoke();
    }

    public async ValueTask DisposeAsync()
    {
        if (_connection is not null)
            await _connection.DisposeAsync();
    }
}
