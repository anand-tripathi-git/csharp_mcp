using Microsoft.Extensions.DependencyInjection;
using ModelContextProtocol.Server;

// ─────────────────────────────────────────────────────────────────────────────
// HTTP / SSE MCP server — mirrors:
//   FastMCP("Binance MCP", port=8000, host="0.0.0.0")
//   mcp.run(transport="streamable-http")
// ─────────────────────────────────────────────────────────────────────────────

var builder = WebApplication.CreateBuilder(args);

// Bind to all interfaces on port 8000, matching Python's host="0.0.0.0", port=8000
builder.WebHost.UseUrls("http://0.0.0.0:8000");

builder.Services
    .AddMcpServer()
    .WithHttpTransport()         // Streamable-HTTP (SSE) transport
    .WithToolsFromAssembly();    // Auto-discovers [McpServerToolType] classes

var app = builder.Build();

// Mount the MCP endpoint — clients connect to http://<host>:8000/mcp
app.MapMcp();

app.Run();
