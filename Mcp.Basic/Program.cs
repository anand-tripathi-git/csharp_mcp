using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;

// Configure the host for a stdio-based MCP server
var builder = Host.CreateApplicationBuilder(args);

// Direct all logs to stderr so they don't interfere with the stdio JSON-RPC transport
builder.Logging.AddConsole(options =>
    options.LogToStandardErrorThreshold = LogLevel.Trace);

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();   // Scans for [McpServerToolType] / [McpServerTool]

await builder.Build().RunAsync();
