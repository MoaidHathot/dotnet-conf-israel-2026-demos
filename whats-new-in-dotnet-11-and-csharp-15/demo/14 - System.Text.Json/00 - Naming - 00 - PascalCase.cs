#:property PublishAot=false

using System.Text.Json;

var quest = new { ringBearer = "Frodo", destination = "Mount Doom", secondBreakfast = true };

Console.WriteLine(JsonSerializer.Serialize(quest));
Console.WriteLine(JsonSerializer.Serialize(quest, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.PascalCase }));
Console.WriteLine(JsonSerializer.Serialize(quest, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower }));
