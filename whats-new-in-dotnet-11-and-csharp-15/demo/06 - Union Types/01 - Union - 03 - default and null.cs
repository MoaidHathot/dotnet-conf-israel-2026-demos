Steed steed = new Horse("Shadowfax");
Steed nothing = default;

steed.Dump();
nothing.Dump();

Console.WriteLine(Ride(steed));
Console.WriteLine(Ride(nothing));

static string Ride(Steed steed) => steed switch
{
    Horse horse => $"{horse.Name} gallops across Rohan",
    Pony pony => $"{pony.Name} carries the luggage",
    Eagle eagle => $"{eagle.Name} flies to Mordor",
    null => "No steed... second breakfast and walk",
};

public record Horse(string Name);
public record Pony(string Name);
public record Eagle(string Name);

public union Steed(Horse, Pony, Eagle);
