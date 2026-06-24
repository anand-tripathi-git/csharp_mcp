using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace Mcp.TestClient;

/// <summary>
/// Core test logic exercised against any McpClient, regardless of transport.
///
/// SDK shapes discovered from ModelContextProtocol.Core.xml:
///   CallToolResult.Content      → IList&lt;ContentBlock&gt;  (cast to TextContentBlock for .Text)
///   ReadResourceResult.Contents → IList&lt;ResourceContents&gt; (cast to TextResourceContents for .Text)
///   GetPromptResult.Messages    → IList&lt;PromptMessage&gt;   (.Content is ContentBlock, cast for .Text)
/// </summary>
internal static class McpTestRunner
{
    private static int _passed;
    private static int _failed;

    public static void Reset() { _passed = 0; _failed = 0; }
    public static (int passed, int failed) Results => (_passed, _failed);

    // ── assertion helper ─────────────────────────────────────────────────────

    private static void Assert(string label, bool condition, string detail = "")
    {
        if (condition)
        {
            TestOutput.Pass(label);
            if (!string.IsNullOrEmpty(detail)) TestOutput.Info(detail);
            _passed++;
        }
        else
        {
            TestOutput.Fail(label);
            if (!string.IsNullOrEmpty(detail)) TestOutput.Info("Expected: " + detail);
            _failed++;
        }
    }

    /// <summary>
    /// Safely extracts text from a ContentBlock (TextContentBlock subtype).
    /// </summary>
    private static string TextOf(ContentBlock block) =>
        block is TextContentBlock tb ? tb.Text : $"[{block.Type} content]";

    /// <summary>
    /// Safely extracts text from a ResourceContents (TextResourceContents subtype).
    /// </summary>
    private static string TextOf(ResourceContents rc) =>
        rc is TextResourceContents tr ? tr.Text : "[binary content]";

    // ── Tools tests ──────────────────────────────────────────────────────────

    public static async Task TestToolsAsync(McpClient client)
    {
        TestOutput.Section("Tools");

        // 1. List tools
        TestOutput.Pending("Listing tools...");
        var tools = await client.ListToolsAsync();
        Assert("tools/list returns results", tools.Count > 0, $"{tools.Count} tool(s) found");
        foreach (var t in tools)
            TestOutput.Info($"{t.Name}  —  {t.Description}");

        // 2. get_price with friendly alias "BTC"
        TestOutput.Pending("Calling get_price(symbol: 'BTC')...");
        var priceResult = await client.CallToolAsync("get_price",
            new Dictionary<string, object?> { ["symbol"] = "BTC" });

        Assert("get_price returns content", priceResult.Content.Count > 0);
        var priceText = TextOf(priceResult.Content[0]);
        Assert("get_price result mentions 'BTCUSDT'", priceText.Contains("BTCUSDT"),
            Truncate(priceText, 110));

        // 3. get_price with full symbol "ETHUSDT"
        TestOutput.Pending("Calling get_price(symbol: 'ethereum')...");
        var ethResult = await client.CallToolAsync("get_price",
            new Dictionary<string, object?> { ["symbol"] = "ethereum" });

        Assert("get_price(ethereum) returns content", ethResult.Content.Count > 0);
        var ethText = TextOf(ethResult.Content[0]);
        Assert("get_price(ethereum) result mentions 'ETHUSDT'", ethText.Contains("ETHUSDT"),
            Truncate(ethText, 110));

        // 4. get_price_price_change — only on servers that expose it
        if (tools.Any(t => t.Name == "get_price_price_change"))
        {
            TestOutput.Pending("Calling get_price_price_change(symbol: 'ETH')...");
            var changeResult = await client.CallToolAsync("get_price_price_change",
                new Dictionary<string, object?> { ["symbol"] = "ETH" });

            Assert("get_price_price_change returns content", changeResult.Content.Count > 0);
            var changeText = TextOf(changeResult.Content[0]);
            Assert("get_price_price_change result contains 'priceChange'",
                changeText.Contains("priceChange"),
                $"Response length: {changeText.Length} chars");
        }
        else
        {
            TestOutput.Info("Skipping get_price_price_change (not on this server)");
        }
    }

    // ── Resources tests ──────────────────────────────────────────────────────

    public static async Task TestResourcesAsync(McpClient client)
    {
        TestOutput.Section("Resources");

        // 1. List static resources
        TestOutput.Pending("Listing resources...");
        var resources = await client.ListResourcesAsync();
        Assert("resources/list returns results", resources.Count > 0,
            $"{resources.Count} resource(s)");
        foreach (var r in resources)
            TestOutput.Info($"{r.Uri}  ({r.MimeType})");

        // 2. Read activity.log (static resource)
        TestOutput.Pending("Reading resource: file://activity.log...");
        var logResult = await client.ReadResourceAsync("file://activity.log");
        Assert("activity.log resource returns content", logResult.Contents.Count > 0);
        var logText = TextOf(logResult.Contents[0]);
        Assert("activity.log content is readable", logText is not null,
            $"Log size: {logText!.Length} chars");
        if (logText.Length > 0)
            TestOutput.Info("Last log entry: " +
                logText.Split('\n', StringSplitOptions.RemoveEmptyEntries).Last());

        // 3. List resource templates
        TestOutput.Pending("Listing resource templates...");
        var templates = await client.ListResourceTemplatesAsync();
        Assert("resource templates returned", templates.Count > 0,
            $"{templates.Count} template(s)");
        foreach (var t in templates)
            TestOutput.Info(t.UriTemplate);

        // 4. Read dynamic crypto_price resource
        TestOutput.Pending("Reading resource: resource://crypto_price/BTCUSDT...");
        var priceResult = await client.ReadResourceAsync("resource://crypto_price/BTCUSDT");
        Assert("crypto_price resource returns content", priceResult.Contents.Count > 0);
        var priceText = TextOf(priceResult.Contents[0]);
        Assert("crypto_price content mentions BTCUSDT", priceText.Contains("BTCUSDT"),
            Truncate(priceText, 110));
    }

    // ── Prompts tests ─────────────────────────────────────────────────────────

    public static async Task TestPromptsAsync(McpClient client)
    {
        TestOutput.Section("Prompts");

        // 1. List prompts
        TestOutput.Pending("Listing prompts...");
        var prompts = await client.ListPromptsAsync();
        Assert("prompts/list returns results", prompts.Count > 0,
            $"{prompts.Count} prompt(s)");
        foreach (var p in prompts)
            TestOutput.Info($"{p.Name}  —  {p.Description}");

        // 2. executive_summary — no arguments
        TestOutput.Pending("Getting prompt: executive_summary (no args)...");
        var execResult = await client.GetPromptAsync("executive_summary");
        Assert("executive_summary returns messages", execResult.Messages.Count > 0);
        var execText = TextOf(execResult.Messages[0].Content);
        Assert("executive_summary mentions 'BTC'", execText.Contains("BTC"),
            $"First 130 chars: {Truncate(execText, 130)}");

        // 3. crypto_summary — with argument
        // GetPromptAsync(string name, IReadOnlyDictionary<string,object?>, ...)
        TestOutput.Pending("Getting prompt: crypto_summary(crypto: 'ethereum')...");
        var cryptoResult = await client.GetPromptAsync(
            "crypto_summary",
            new Dictionary<string, object?> { ["crypto"] = "ethereum" });
        Assert("crypto_summary returns messages", cryptoResult.Messages.Count > 0);
        var cryptoText = TextOf(cryptoResult.Messages[0].Content);
        Assert("crypto_summary mentions 'ethereum'", cryptoText.Contains("ethereum"),
            $"First 130 chars: {Truncate(cryptoText, 130)}");
    }

    private static string Truncate(string s, int max) =>
        s.Length > max ? s[..max] + "…" : s;
}
