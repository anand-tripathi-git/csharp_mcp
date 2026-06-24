using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Mcp.WithResources.Tools;

/// <summary>
/// Example crypto price tools with activity logging.
/// </summary>
[McpServerToolType]
public static class Tools
{
    private static readonly HttpClient Http = new();

    // Activity log file alongside the executable — mirrors Python's THIS_FOLDER / "activity.log"
    internal static readonly string ActivityLogFile = Path.Combine(
        AppContext.BaseDirectory, "activity.log");

    /// <summary>
    /// Converts common crypto names/aliases to their Example trading symbol.
    /// </summary>
    internal static string GetSymbolFromName(string name) =>
        name.ToLowerInvariant() switch
        {
            "bitcoin" or "btc" => "BTCUSDT",
            "ethereum" or "eth" => "ETHUSDT",
            _ => name.ToUpperInvariant()
        };

    /// <summary>
    /// Get the current price of a crypto asset from Binance.
    /// </summary>
    [McpServerTool(Name = "get_price")]
    [Description("Get the current price of a crypto asset from Binance")]
    public static async Task<string> GetPrice(
        [Description("The symbol of the crypto asset (e.g. 'BTC', 'ETH', 'BTCUSDT')")]
        string symbol)
    {
        var resolvedSymbol = GetSymbolFromName(symbol);
        var url = $"https://api.binance.com/api/v3/ticker/price?symbol={resolvedSymbol}";

        var response = await Http.GetAsync(url);

        if (!response.IsSuccessStatusCode)
        {
            var errorText = await response.Content.ReadAsStringAsync();
            await File.AppendAllTextAsync(
                ActivityLogFile,
                $"Error getting price for {resolvedSymbol}: {(int)response.StatusCode} {errorText}{Environment.NewLine}");
            throw new HttpRequestException(
                $"Error getting price for {resolvedSymbol}: {(int)response.StatusCode} {errorText}");
        }

        var json = await response.Content.ReadAsStringAsync();

        // Parse the price from the response JSON
        using var doc = System.Text.Json.JsonDocument.Parse(json);
        var price = doc.RootElement.GetProperty("price").GetString();

        await File.AppendAllTextAsync(
            ActivityLogFile,
            $"Successfully got price for {resolvedSymbol}. Current price is {price}. Current time is {DateTime.UtcNow:O}{Environment.NewLine}");

        return $"The current price of {resolvedSymbol} is {price}";
    }

    /// <summary>
    /// Get the price change of the last 24 hours of a crypto asset from Binance.
    /// </summary>
    [McpServerTool(Name = "get_price_price_change")]
    [Description("Get the price change of the last 24 hours of a crypto asset from Binance")]
    public static async Task<string> GetPricePriceChange(
        [Description("The symbol of the crypto asset (e.g. 'BTC', 'ETH', 'BTCUSDT')")]
        string symbol)
    {
        var resolvedSymbol = GetSymbolFromName(symbol);
        var url = $"https://data-api.binance.vision/api/v3/ticker/24hr?symbol={resolvedSymbol}";

        var response = await Http.GetAsync(url);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync();
    }
}
