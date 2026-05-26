namespace TurboEISCP.Connection;

public interface IEiscpClientFactory
{
    Task<IReadOnlyList<EiscpEndpoint>> DiscoverAsync(
        TimeSpan timeout,
        CancellationToken ct = default);

    IEiscpConnection Connect(EiscpEndpoint endpoint);
}
