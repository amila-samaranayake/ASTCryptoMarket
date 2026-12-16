using ASTCryptoMarket.Application;
using ASTCryptoMarket.Domain;
using System.Net.Http.Json;
using System.Text.Json;

namespace ASTCryptoMarket.Infrastructure;

public class BlockchainTickerClient(HttpClient client) : ITickerSource
{
    public async Task<IReadOnlyList<MarketTicker>> GetTickersAsync(CancellationToken cancellationToken = default)
    {
        const string url = "https://api.blockchain.com/v3/exchange/tickers";

        var response = await client.GetFromJsonAsync<List<TickerResponse>>(
            url, cancellationToken);

        if (response is null)
            throw new JsonException("Expected an array of market tickers.");

        return response.Select(ToMarketTicker).ToList();
    }

    private static MarketTicker ToMarketTicker(TickerResponse ticker)
    {
        var parts = ticker.Symbol?.Split('-');

        if (parts is not [var baseCurrency, var quoteCurrency] ||
            string.IsNullOrWhiteSpace(baseCurrency) ||
            string.IsNullOrWhiteSpace(quoteCurrency))
        {
            throw new JsonException($"Invalid trading pair: '{ticker.Symbol}'.");
        }

        var pair = new TradingPair(baseCurrency, quoteCurrency);
        return new MarketTicker(pair, ticker.LastTradePrice);
    }
}
