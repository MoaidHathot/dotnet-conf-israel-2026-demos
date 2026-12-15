#:package ModelContextProtocol@2.4.1

using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

await using var palantir = await McpClient.CreateAsync(new StdioClientTransport(new()
{
    Name = "Palantir",
    Command = "dnx",
    Arguments = ["MiddleEarth.Palantir.Mcp", "--source", "../nupkg"],
    WorkingDirectory = "Moria",
}));

var tools = await palantir.ListToolsAsync();
tools.Select(tool => new { tool.Name, tool.Description }).ToArray().Dump();

CallToolResult vision = await palantir.CallToolAsync("see", new Dictionary<string, object?> { ["place"] = "Mordor" });
vision.Content.OfType<TextContentBlock>().Single().Text.Dump();
