using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;

var builder = Host.CreateApplicationBuilder(args);

// All logs go to stderr to avoid corrupting the stdio JSON-RPC transport
builder.Logging.AddConsole(options =>
    options.LogToStandardErrorThreshold = LogLevel.Trace);

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly()       // Registers [McpServerToolType] classes
    .WithResourcesFromAssembly()   // Registers [McpServerResourceType] classes
    .WithPromptsFromAssembly();    // Registers [McpServerPromptType] classes

await builder.Build().RunAsync();
