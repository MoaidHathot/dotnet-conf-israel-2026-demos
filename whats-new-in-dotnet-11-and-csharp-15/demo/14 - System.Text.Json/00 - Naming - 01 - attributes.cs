#:property PublishAot=false

using System.Text.Json;
using System.Text.Json.Serialization;

var quest = new Quest { RingBearer = "Frodo", Destination = "Mount Doom", Companion = null, EtaInDays = 185 };

Console.WriteLine(JsonSerializer.Serialize(quest));
Console.WriteLine(JsonSerializer.Serialize(quest, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.PascalCase }));

[JsonNamingPolicy(JsonKnownNamingPolicy.SnakeCaseLower)]
[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
public class Quest
{
    [JsonNamingPolicy(JsonKnownNamingPolicy.KebabCaseLower)]
    public required string RingBearer { get; init; }

    public required string Destination { get; init; }

    public string? Companion { get; init; }

    [JsonPropertyName("ETA")]
    public int EtaInDays { get; init; }
}
