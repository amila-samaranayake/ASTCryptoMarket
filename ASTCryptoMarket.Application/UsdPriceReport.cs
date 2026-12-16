

namespace ASTCryptoMarket.Application;

public sealed class UsdPriceReport(ITickerSource tickerSource)
{
    public async Task<IReadOnlyList<UsdMarketPrice>> GetPricesAsync(CancellationToken cancellationToken = default)
    {
        var tickers = await tickerSource.GetTickersAsync(cancellationToken);

        return tickers
            .Where(t => t.Pair.QuoteCurrency == "USD" 
                     && t.LastTradePrice != 0m)
            .Select(t => new UsdMarketPrice(
                t.Pair.BaseCurrency, 
                t.LastTradePrice))
            .ToList();
    }
}
