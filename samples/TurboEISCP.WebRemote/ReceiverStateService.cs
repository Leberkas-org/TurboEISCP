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

        var materializer = _system.Materializer();

        _connection.Events
            .RunForeach(evt =>
            {
                switch (evt)
                {
                    case { Code: "PWR" }:
                        IsPoweredOn = evt.Parameter == "01";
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
            }, materializer);
    }

    private void SendInitialQueries()
    {
        SendCommand(new RawOnkyoCommand("PWR", "QSTN"));
        SendCommand(new RawOnkyoCommand("MVL", "QSTN"));
        SendCommand(new RawOnkyoCommand("AMT", "QSTN"));
        SendCommand(new RawOnkyoCommand("SLI", "QSTN"));
    }

    public void SetPower(bool on) =>
        SendCommand(new RawOnkyoCommand("PWR", on ? "01" : "00"));

    public void SetVolume(int level) =>
        SendCommand(new RawOnkyoCommand("MVL", level.ToString("X2")));

    public void SetMute(bool muted) =>
        SendCommand(new RawOnkyoCommand("AMT", muted ? "01" : "00"));

    public void SetInput(string inputCode) =>
        SendCommand(new RawOnkyoCommand("SLI", inputCode));

    private void SendCommand(IOnkyoCommand command)
    {
        if (_connection is null) return;

        var materializer = _system.Materializer();
        Source.Single(command)
            .RunWith(_connection.Commands, materializer);
    }

    public async ValueTask DisposeAsync()
    {
        if (_connection is not null)
            await _connection.DisposeAsync();
    }
}
