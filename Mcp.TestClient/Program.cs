using Mcp.TestClient;

// ─────────────────────────────────────────────────────────────────────────────
// Example MCP — C# Test Client
//
// Usage:
//   dotnet run                          → tests Mcp.WithPrompts (most features)
//   dotnet run -- stdio basic           → tests Mcp.Basic
//   dotnet run -- stdio resources       → tests Mcp.WithResources
//   dotnet run -- stdio prompts         → tests Mcp.WithPrompts  (default)
//   dotnet run -- http                  → tests Mcp.Http (server must be running)
// ─────────────────────────────────────────────────────────────────────────────

Console.OutputEncoding = System.Text.Encoding.UTF8;

var transport = args.Length > 0 ? args[0].ToLowerInvariant() : "stdio";
var target    = args.Length > 1 ? args[1].ToLowerInvariant() : "prompts";

// Walk up from the .csproj directory until we find the solution file (BinanceMcp.slnx).
// This works whether we run via `dotnet run`, from the bin/ output, or after publish.
static string FindSolutionDir()
{
    // Start from the TestClient project directory embedded at compile time
    var dir = new DirectoryInfo(AppContext.BaseDirectory);
    while (dir is not null)
    {
        if (dir.GetFiles("*.slnx").Length > 0 || dir.GetFiles("*.sln").Length > 0)
            return dir.FullName;
        dir = dir.Parent;
    }
    // Fallback: assume we are already in the solution directory
    return Directory.GetCurrentDirectory();
}

var solutionDir = FindSolutionDir();

switch (transport)
{
    case "stdio":
        var projectName = target switch
        {
            "basic"     => "Mcp.Basic",
            "resources" => "Mcp.WithResources",
            _           => "Mcp.WithPrompts"
        };
        var projectPath = Path.Combine(solutionDir, projectName);
        await StdioTests.RunAsync(projectPath, projectName);
        break;

    case "http":
        await HttpTests.RunAsync("http://localhost:8000/mcp");
        break;

    default:
        Console.WriteLine($"Unknown transport '{transport}'. Use 'stdio' or 'http'.");
        return 1;
}

return 0;
