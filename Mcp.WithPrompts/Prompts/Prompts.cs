using System.ComponentModel;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Server;

namespace Mcp.WithPrompts.Prompts;

/// <summary>
/// MCP Prompts for the Example server.
/// </summary>
[McpServerPromptType]
public static class ExamplePrompts
{
    /// <summary>
    /// Returns an executive summary prompt for Bitcoin and Ethereum.
    /// Mirrors: @mcp.prompt() def executive_summary()
    /// </summary>
    [McpServerPrompt(Name = "executive_summary")]
    [Description("Returns an executive summary prompt for Bitcoin and Ethereum prices")]
    public static ChatMessage ExecutiveSummary() =>
        new(ChatRole.User, """
            Get the prices of the following crypto assets: BTC, ETH

            Provide me with an executive summary including the
            two-sentence summary of the crypto asset, the current price,
            the price change in the last 24 hours, and the percentage change
            in the last 24 hours.

            When using the get_price and get_price_price_change tools,
            use the symbol as the argument.

            Symbols: For bitcoin/btc, the symbol is "BTCUSDT".
            Symbols: For ethereum/eth, the symbol is "ETHUSDT".
            """);

    /// <summary>
    /// Returns a parameterised summary prompt for a specific crypto asset.
    /// Mirrors: @mcp.prompt() def crypto_summary(crypto: str)
    /// </summary>
    [McpServerPrompt(Name = "crypto_summary")]
    [Description("Returns a summary prompt for a specific crypto asset")]
    public static ChatMessage CryptoSummary(
        [Description("The name or symbol of the crypto asset (e.g. 'bitcoin', 'BTC', 'eth')")]
        string crypto) =>
        new(ChatRole.User, $"""
            Get the current price of the following crypto asset:
            {crypto}
            and also provide a summary of the price changes in the last 24 hours.

            When using the get_price and get_price_price_change tools, use the symbol as the argument.
            Symbols: For bitcoin/btc, the symbol is "BTCUSDT".
            Symbols: For ethereum/eth, the symbol is "ETHUSDT".
            """);
}
