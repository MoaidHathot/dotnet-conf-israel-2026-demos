#:property PublishAot=false

using System.Text.Json;
using System.Text.Json.Serialization;

Age[] ages = [50, 111, "Eldest"];
var json = JsonSerializer.Serialize(ages);
Console.WriteLine(json);

JsonSerializer.Deserialize<Age[]>(json).Dump();

Steed steed = JsonSerializer.Deserialize<Steed>("""{"Name":"Gwaihir","Wingspan":12}""");
steed.Dump();

public union Age(int, string);

public record Horse(string Name, int Speed);
public record Eagle(string Name, int Wingspan);

[JsonUnion(TypeClassifier = typeof(JsonUnionTypeStructuralClassifier))]
public union Steed(Horse, Eagle);
