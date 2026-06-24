using Microsoft.Extensions.Logging;
using ModelContextProtocol.Client;

namespace Mcp.TestClient;

/// <summary>
/// Tests the stdio-based MCP servers (Basic, WithResources, WithPrompts)
/// by spawning them as child processes via StdioClientTransport.
/// </summary>
internal static class StdioTests
{
    public static async Task RunAsync(string projectPath, string projectName)
    {
        TestOutput.Header($"stdio  ▶  {projectName}");
        Console.WriteLine($"  Project: {projectPath}");

        bool hasResources = projectName.Contains("Resources") || projectName.Contains("Prompts");
        bool hasPrompts   = projectName.Contains("Prompts");

        // StdioClientTransport launches the server as a child process.
        // Equivalent to Python: StdioServerParameters(command="dotnet", args=["run",...])
        var transport = new StdioClientTransport(new StdioClientTransportOptions
        {
            Name      = projectName,
            Command   = "dotnet",
            Arguments = ["run", "--project", projectPath, "--no-build"],
        });

        using var loggerFactory = LoggerFactory.Create(b =>
            b.AddConsole().SetMinimumLevel(LogLevel.Warning));

        McpTestRunner.Reset();

        try
        {
            TestOutput.Pending($"Starting server (dotnet run --project {projectName} --no-build)...");

            // McpClient.CreateAsync — the factory method from the SDK
            await using var client = await McpClient.CreateAsync(
                transport, loggerFactory: loggerFactory);

            TestOutput.Pass("Server started and MCP handshake completed");

            await McpTestRunner.TestToolsAsync(client);

            if (hasResources)
                await McpTestRunner.TestResourcesAsync(client);

            if (hasPrompts)
                await McpTestRunner.TestPromptsAsync(client);
        }
        catch (Exception ex)
        {
            TestOutput.Fail("Unexpected error during test run", ex);
        }

        var (passed, failed) = McpTestRunner.Results;
        TestOutput.Summary(passed, failed);
    }
}
