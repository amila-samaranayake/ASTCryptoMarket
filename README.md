# ASTCryptoMarket

A .NET 10 console app that reads market prices from the Blockchain.com Exchange API. It displays the cryptocurrency code and last trade price for each USD trading pair with a non zero price. For example, `BTC-USD` appears as `BTC`, while `BTC-USDT` is excluded.

## Run

From the solution folder, run:

```sh
dotnet run --project ASTCryptoMarket.Console
```

## Tests

```sh
dotnet test
```

The tests run offline and cover USD filtering, returning all qualifying prices, and reading trading pairs and prices from the API response.

## Project structure

- **Domain** defines trading pairs and market tickers.
- **Application** filters tickers and builds the USD price report.
- **Infrastructure** fetches and parses the API response.
- **Console** runs the report and prints the results.
