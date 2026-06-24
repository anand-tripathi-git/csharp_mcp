using Microsoft.Extensions.Logging;
using ModelContextProtocol.Client;

namespace Mcp.TestClient;

/// <summary>
/// Tests ExampleMcp.Http over HTTP transport.
/// The HTTP server must already be running:
///   dotnet run --project ExampleMcp.Http
/// </summary>
internal static class HttpTests
{
    public static async Task RunAsync(string serverUrl)
    {
        TestOutput.Header($"HTTP  ▶  {serverUrl}");
        Console.WriteLine("  ⚠  Make sure ExampleMcp.Http is running first:");
        Console.WriteLine("     dotnet run --project ExampleMcp.Http");

        // HttpClientTransport supports both SSE and Streamable-HTTP (auto-detected)
        var transport = new HttpClientTransport(new HttpClientTransportOptions
        {
            Endpoint = new Uri(serverUrl),
        });

        using var loggerFactory = LoggerFactory.Create(b =>
            b.AddConsole().SetMinimumLevel(LogLevel.Warning));

        McpTestRunner.Reset();

        try
        {
            TestOutput.Pending($"Connecting to {serverUrl}...");

            await using var client = await McpClient.CreateAsync(
                transport, loggerFactory: loggerFactory);

            TestOutput.Pass("Connected and MCP handshake completed");

            // ExampleMcp.Http only exposes the get_price tool
            await McpTestRunner.TestToolsAsync(client);

            // Verify no resources or prompts bleed through
            TestOutput.Section("Verifying HTTP-only scope");

            TestOutput.Pending("Listing resources (expecting 0)...");
            var resources = await client.ListResourcesAsync();
            if (resources.Count == 0)
                TestOutput.Pass("resources/list correctly returns 0 resources");
            else
                TestOutput.Info($"Server returned {resources.Count} resource(s) (unexpected for Http project)");

            TestOutput.Pending("Listing prompts (expecting 0)...");
            var prompts = await client.ListPromptsAsync();
            if (prompts.Count == 0)
                TestOutput.Pass("prompts/list correctly returns 0 prompts");
            else
                TestOutput.Info($"Server returned {prompts.Count} prompt(s) (unexpected for Http project)");
        }
        catch (HttpRequestException ex) when
            (ex.Message.Contains("refused") || ex.Message.Contains("connect") || ex.Message.Contains("actively refused"))
        {
            TestOutput.Fail("Cannot connect — is ExampleMcp.Http running on port 8000?", ex);
        }
        catch (Exception ex)
        {
            TestOutput.Fail("Unexpected error during HTTP test run", ex);
        }

        var (passed, failed) = McpTestRunner.Results;
        TestOutput.Summary(passed, failed);
    }
}
