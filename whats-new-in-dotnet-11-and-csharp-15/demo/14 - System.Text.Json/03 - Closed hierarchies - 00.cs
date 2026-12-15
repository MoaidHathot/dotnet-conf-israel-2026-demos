#:property PublishAot=false

using System.Text.Json;
using System.Text.Json.Serialization;

Realm[] realms = [new Shire(), new Gondor("Denethor"), new Mordor()];
var json = JsonSerializer.Serialize(realms);
Console.WriteLine(json);

JsonSerializer.Deserialize<Realm[]>(json).Dump();

[JsonPolymorphic(InferClosedTypePolymorphism = true)]
public closed record Realm;
public record Shire : Realm;
public record Gondor(string Steward) : Realm;
public record Mordor : Realm;
