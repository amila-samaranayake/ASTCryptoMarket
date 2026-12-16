using System.Net;
using System.Text;

namespace ASTCryptoMarket.Infrastructure.Tests;

public class BlockchainTickerClientTests
{
    [Fact]
    public async Task ReadsTradingPairAndLastTradePriceFromJson()
    {
        const string json = """
            [
                {
                    "symbol": "BTC-USD",
                    "price_24h": "4998.0",
                    "volume_24h": "0.3015",
                    "last_trade_price": "5000.0"
                }
            ]
            """;

        using var httpClient = new HttpClient(new StubHttpHandler(json));
        var client = new BlockchainTickerClient(httpClient);

        var tickers = await client.GetTickersAsync();

        var ticker = Assert.Single(tickers);
        Assert.Equal("BTC", ticker.Pair.BaseCurrency);
        Assert.Equal("USD", ticker.Pair.QuoteCurrency);
        Assert.Equal(5000m, ticker.LastTradePrice);
    }

    private sealed class StubHttpHandler(string json) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

            return Task.FromResult(response);
        }
    }
}