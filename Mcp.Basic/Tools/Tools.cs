using ModelContextProtocol.Server;
using System.ComponentModel;

namespace Mcp.Basic.Tools;

/// <summary>
/// Example crypto price tools exposed via MCP.
/// </summary>
[McpServerToolType]
public static class Tools
{
    private static readonly HttpClient Http = new();

    /// <summary>
    /// Converts common crypto names/aliases to their Example trading symbol.
    /// Mirrors Python's get_symbol_from_name() helper.
    /// </summary>
    private static string GetSymbolFromName(string name)
    {
        return name.ToLowerInvariant() switch
        {
            "bitcoin" or "btc" => "BTCUSDT",
            "ethereum" or "eth" => "ETHUSDT",
            _ => name.ToUpperInvariant()
        };
    }

    /// <summary>
    /// Get the current price of a crypto asset from Binance.
    /// Mirrors the @mcp.tool() get_price() function.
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
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        return json;
    }

    /// <summary>
    /// Get the price change of the last 24 hours of a crypto asset from Binance.
    /// Mirrors the @mcp.tool() get_price_price_change() function.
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

        var json = await response.Content.ReadAsStringAsync();
        return json;
    }
}
