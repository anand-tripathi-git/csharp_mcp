using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Mcp.Http.Tools;

/// <summary>
/// Binance crypto price tool exposed via HTTP MCP server.
/// </summary>
[McpServerToolType]
public static class Tools
{
    private static readonly HttpClient Http = new();

    /// <summary>
    /// Converts common crypto names/aliases to their Binance trading symbol.
    /// </summary>
    private static string GetSymbolFromName(string name) =>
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
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync();
    }
}
