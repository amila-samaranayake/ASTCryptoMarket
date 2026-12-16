using System.Text.Json.Serialization;

namespace ASTCryptoMarket.Infrastructure;

internal sealed class TickerResponse
{
    public required string Symbol { get; init; }

    [JsonPropertyName("last_trade_price")]
    public required decimal LastTradePrice { get; init; }
}
