Steed[] steeds = [new Horse("Shadowfax"), new Pony("Bill"), new Eagle("Gwaihir"), default];
steeds.Dump();

foreach (var steed in steeds)
{
    Console.WriteLine($"{steed.Name} {steed.Ride()}");
}

public record Horse(string Name);
public record Pony(string Name);
public record Eagle(string Name);

public union Steed(Horse, Pony, Eagle)
{
    public string Name => this switch
    {
        Horse horse => horse.Name,
        Pony pony => pony.Name,
        Eagle eagle => eagle.Name,
        null => "Nobody",
    };

    public string Ride() => this switch
    {
        Horse => "gallops across Rohan",
        Pony => "carries the luggage",
        Eagle => "flies to Mordor",
        null => "walks",
    };
}
