#!/usr/bin/env python3
"""
Manual test client for the C# MCP servers.
Tests both stdio and HTTP transports.

Usage:
    # Test a stdio server (Basic, WithResources, WithPrompts)
    python test_csharp_mcp.py stdio

    # Test the HTTP server (must be running: dotnet run --project BinanceMcp.Http)
    python test_csharp_mcp.py http
"""

import asyncio
import sys
from pathlib import Path

ROOT = Path(__file__).parent.parent  # mcp-experiments/
CSHARP_MCP = Path(__file__).parent   # csharp_mcp/


# ─────────────────────────────────────────────────────────────
# STDIO test  — targets BinanceMcp.WithPrompts (most features)
# ─────────────────────────────────────────────────────────────
async def test_stdio():
    from mcp import ClientSession, StdioServerParameters
    from mcp.client.stdio import stdio_client

    project = CSHARP_MCP / "BinanceMcp.WithPrompts"

    server_params = StdioServerParameters(
        command="dotnet",
        args=["run", "--project", str(project), "--no-build"],
        env=None,
    )

    print("=" * 60)
    print("Testing BinanceMcp.WithPrompts over stdio")
    print("=" * 60)

    async with stdio_client(server_params) as (read, write):
        async with ClientSession(read, write) as session:
            await session.initialize()

            # 1. List available tools
            tools = await session.list_tools()
            print(f"\n✅ Tools ({len(tools.tools)}):")
            for t in tools.tools:
                print(f"   • {t.name} — {t.description}")

            # 2. List available resources
            resources = await session.list_resources()
            print(f"\n✅ Resources ({len(resources.resources)}):")
            for r in resources.resources:
                print(f"   • {r.uri}")

            # 3. List available resource templates
            templates = await session.list_resource_templates()
            print(f"\n✅ Resource Templates ({len(templates.resourceTemplates)}):")
            for t in templates.resourceTemplates:
                print(f"   • {t.uriTemplate}")

            # 4. List available prompts
            prompts = await session.list_prompts()
            print(f"\n✅ Prompts ({len(prompts.prompts)}):")
            for p in prompts.prompts:
                print(f"   • {p.name} — {p.description}")

            # 5. Call get_price
            print("\n⏳ Calling get_price(symbol='BTC')...")
            result = await session.call_tool("get_price", arguments={"symbol": "BTC"})
            print(f"✅ get_price result: {result.content[0].text}")

            # 6. Call get_price_price_change
            print("\n⏳ Calling get_price_price_change(symbol='ETH')...")
            result = await session.call_tool("get_price_price_change", arguments={"symbol": "ETH"})
            print(f"✅ get_price_price_change: (returned {len(result.content[0].text)} chars of JSON)")

            # 7. Read activity.log resource (static)
            print("\n⏳ Reading resource: file://activity.log...")
            resource = await session.read_resource("file://activity.log")
            log_text = resource.contents[0].text
            print(f"✅ activity.log ({len(log_text)} chars):\n{log_text[:300]}")

            # 8. Read crypto_price resource template
            print("\n⏳ Reading resource: resource://crypto_price/BTCUSDT...")
            resource = await session.read_resource("resource://crypto_price/BTCUSDT")
            print(f"✅ crypto_price resource: {resource.contents[0].text}")

            # 9. Get executive_summary prompt
            print("\n⏳ Getting prompt: executive_summary...")
            prompt = await session.get_prompt("executive_summary")
            print(f"✅ executive_summary prompt ({len(prompt.messages)} message(s))")

            # 10. Get crypto_summary prompt with argument
            print("\n⏳ Getting prompt: crypto_summary(crypto='bitcoin')...")
            prompt = await session.get_prompt("crypto_summary", arguments={"crypto": "bitcoin"})
            print(f"✅ crypto_summary prompt text (first 120 chars):")
            print(f"   {prompt.messages[0].content.text[:120]}...")

    print("\n🎉 All stdio tests passed!")


# ─────────────────────────────────────────────────────────────
# HTTP test  — targets BinanceMcp.Http (must be running first)
# ─────────────────────────────────────────────────────────────
async def test_http():
    from mcp import ClientSession
    from mcp.client.streamable_http import streamable_http_client

    url = "http://localhost:8000/mcp"

    print("=" * 60)
    print(f"Testing BinanceMcp.Http over HTTP ({url})")
    print("Make sure you ran: dotnet run --project BinanceMcp.Http")
    print("=" * 60)

    async with streamable_http_client(url) as (read, write):
        async with ClientSession(read, write) as session:
            await session.initialize()

            tools = await session.list_tools()
            print(f"\n✅ Tools ({len(tools.tools)}):")
            for t in tools.tools:
                print(f"   • {t.name} — {t.description}")

            print("\n⏳ Calling get_price(symbol='bitcoin')...")
            result = await session.call_tool("get_price", arguments={"symbol": "bitcoin"})
            print(f"✅ get_price result: {result.content[0].text}")

    print("\n🎉 All HTTP tests passed!")


if __name__ == "__main__":
    mode = sys.argv[1] if len(sys.argv) > 1 else "stdio"
    if mode == "http":
        asyncio.run(test_http())
    else:
        asyncio.run(test_stdio())
