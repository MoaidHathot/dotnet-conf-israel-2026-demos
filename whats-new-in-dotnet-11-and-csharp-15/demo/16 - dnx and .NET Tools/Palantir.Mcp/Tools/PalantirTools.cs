using System.ComponentModel;
using ModelContextProtocol.Server;

/// <summary>
/// The palantir, as MCP tools. MCP clients (and the AI agents behind them) can call these.
/// </summary>
internal class PalantirTools
{
    [McpServerTool]
    [Description("Looks through the palantir at a place in Middle-earth and describes what it shows.")]
    public string See([Description("A place in Middle-earth, for example Mordor or the Shire")] string place)
        => place.Trim().ToLowerInvariant() switch
        {
            "mordor" => "A great Eye, lidless, wreathed in flame.",
            "isengard" => "Saruman, and pits full of Uruk-hai.",
            "the shire" or "shire" => "Hobbits. Second breakfast is being served.",
            "minas tirith" => "A white city, and a steward looking into the wrong stone.",
            _ => $"Only mist over {place}. The stone shows what it wants to show.",
        };
}
