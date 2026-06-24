namespace Mcp.TestClient;

/// <summary>
/// Console output helpers — coloured pass/fail markers and section headers.
/// </summary>
internal static class TestOutput
{
    public static void Header(string title)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(new string('═', 60));
        Console.WriteLine($"  {title}");
        Console.WriteLine(new string('═', 60));
        Console.ResetColor();
    }

    public static void Section(string name)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine($"── {name} ──────────────────────────────────────");
        Console.ResetColor();
    }

    public static void Pass(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("  ✔ ");
        Console.ResetColor();
        Console.WriteLine(message);
    }

    public static void Info(string message)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("    │ ");
        Console.ResetColor();
        Console.WriteLine(message);
    }

    public static void Pending(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("  ⏳ ");
        Console.ResetColor();
        Console.WriteLine(message);
    }

    public static void Fail(string message, Exception? ex = null)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("  ✘ ");
        Console.ResetColor();
        Console.WriteLine(message);
        if (ex is not null)
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine($"    {ex.Message}");
            Console.ResetColor();
        }
    }

    public static void Summary(int passed, int failed)
    {
        Console.WriteLine();
        if (failed == 0)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  🎉 All {passed} tests passed!");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  ❌ {failed} of {passed + failed} tests FAILED.");
        }
        Console.ResetColor();
        Console.WriteLine();
    }
}
