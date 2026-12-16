using ASTCryptoMarket.Domain;

namespace ASTCryptoMarket.Application;

public interface ITickerSource
{
    Task<IReadOnlyList<MarketTicker>> GetTickersAsync(CancellationToken cancellationToken = default);
}