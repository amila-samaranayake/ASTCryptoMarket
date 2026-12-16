using ASTCryptoMarket.Domain;

namespace ASTCryptoMarket.Application.Tests;

public class GetUsdMarketPricesTests
{
    [Fact]
    public async Task ReturnsBaseCurrencyAndPriceForNonZeroUsdMarkets()
    {
        MarketTicker[] tickers =
        [
            new(new TradingPair("BTC", "USD"), 5000m),
            new(new TradingPair("ETH", "USDT"), 3000m),
            new(new TradingPair("SOL", "USD"), 0m),
            new(new TradingPair("USD", "EUR"), 0.92m)
        ];

        var report = new UsdPriceReport(new StubTickerSource(tickers));

        var result = await report.GetPricesAsync();

        var price = Assert.Single(result);
        Assert.Equal("BTC", price.Code);
        Assert.Equal(5000m, price.LastTradePrice);
    }

    [Fact]
    public async Task ReturnsAllQualifyingUsdPairs()
    {
        MarketTicker[] tickers =
        [
            new(new TradingPair("BTC", "USD"), 5000m),
            new(new TradingPair("ETH", "USD"), 2000m)
        ];

        var report = new UsdPriceReport(new StubTickerSource(tickers));

        var result = await report.GetPricesAsync();

        Assert.Equal(2, result.Count);
        Assert.Contains(new UsdMarketPrice("BTC", 5000m), result);
        Assert.Contains(new UsdMarketPrice("ETH", 2000m), result);
    }

    private sealed class StubTickerSource(IReadOnlyList<MarketTicker> tickers) : ITickerSource
    {
        public Task<IReadOnlyList<MarketTicker>> GetTickersAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(tickers);
        }
    }
}
