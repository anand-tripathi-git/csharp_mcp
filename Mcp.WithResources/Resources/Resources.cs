using System.ComponentModel;
using ModelContextProtocol.Server;
using ModelContextProtocol.Protocol;
using Mcp.WithResources.Tools;

namespace Mcp.WithResources.Resources;

/// <summary>
/// MCP Resources exposed by the Example server.
/// </summary>
[McpServerResourceType]
public static class BinanceResources
{
    /// <summary>
    /// Exposes the activity log file as an MCP resource.
    /// Mirrors: @mcp.resource("file://activity.log") def activity_log()
    /// </summary>
    [McpServerResource(UriTemplate = "file://activity.log", Name = "activity_log", MimeType = "text/plain")]
    [Description("The activity log of all get_price tool calls")]
    public static async Task<ResourceContents> GetActivityLog()
    {
        var text = File.Exists(Tools.Tools.ActivityLogFile)
            ? await File.ReadAllTextAsync(Tools.Tools.ActivityLogFile)
            : string.Empty;

        return new TextResourceContents
        {
            Uri = "file://activity.log",
            MimeType = "text/plain",
            Text = text
        };
    }

    /// <summary>
    /// Dynamic resource that fetches the live price for any crypto symbol via URI template.
    /// Mirrors: @mcp.resource("resource://crypto_price/{symbol}") def get_crypto_price(symbol)
    /// </summary>
    [McpServerResource(UriTemplate = "resource://crypto_price/{symbol}", Name = "crypto_price", MimeType = "text/plain")]
    [Description("Live price of a crypto asset fetched from Binance")]
    public static async Task<ResourceContents> GetCryptoPrice(string symbol)
    {
        var uri = $"resource://crypto_price/{symbol}";

        // Delegate to the tool method to avoid duplicating HTTP logic
        var priceText = await Tools.Tools.GetPrice(symbol);

        return new TextResourceContents
        {
            Uri = uri,
            MimeType = "text/plain",
            Text = priceText
        };
    }
}
