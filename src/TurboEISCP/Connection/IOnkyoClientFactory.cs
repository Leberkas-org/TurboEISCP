namespace TurboEISCP.Connection;

public interface IOnkyoClientFactory
{
    Task<IReadOnlyList<OnkyoEndpoint>> DiscoverAsync(
        TimeSpan timeout,
        CancellationToken ct = default);

    IOnkyoConnection Connect(OnkyoEndpoint endpoint);
}
