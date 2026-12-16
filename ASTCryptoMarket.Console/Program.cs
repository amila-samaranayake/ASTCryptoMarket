using ASTCryptoMarket.Application;
using ASTCryptoMarket.Infrastructure;
using System.Text.Json;
using static System.Console;

using var client = new HttpClient();
var source = new BlockchainTickerClient(client);
var report = new UsdPriceReport(source);

try
{
    var prices = await report.GetPricesAsync();

    if (prices.Count == 0)
        WriteLine("No USD markets with a non-zero last trade price were found.");

    foreach (var price in prices)
        WriteLine($"{price.Code}: {price.LastTradePrice} USD");
}
catch (HttpRequestException ex)
{
    Error.WriteLine($"Could not fetch market prices: {ex.Message}");
    Environment.ExitCode = 1;
}
catch (TaskCanceledException)
{
    Error.WriteLine("The request for market prices timed out.");
    Environment.ExitCode = 1;
}
catch (JsonException ex)
{
    Error.WriteLine($"Could not read the market data: {ex.Message}");
    Environment.ExitCode = 1;
}
