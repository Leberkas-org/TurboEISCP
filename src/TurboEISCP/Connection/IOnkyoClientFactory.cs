namespace TurboEISCP.Connection;

public interface IOnkyoClientFactory
{
    Task<IReadOnlyList<OnkyoEndpoint>> DiscoverAsync(
        TimeSpan timeout,
        CancellationToken ct = default);

    Task<IOnkyoConnection> ConnectAsync(
        OnkyoEndpoint endpoint,
        CancellationToken ct = default);
}
