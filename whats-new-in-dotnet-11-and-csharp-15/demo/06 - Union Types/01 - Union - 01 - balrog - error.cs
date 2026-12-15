Steed steed = new Horse("Shadowfax");
steed.Dump();

Console.WriteLine(Ride(steed));
Console.WriteLine(Ride(new Pony("Bill")));
Console.WriteLine(Ride(new Eagle("Gwaihir")));
Console.WriteLine(Ride("a Balrog"));

static string Ride(Steed steed) => steed switch
{
    Horse horse => $"{horse.Name} gallops across Rohan",
    Pony pony => $"{pony.Name} carries the luggage",
    Eagle eagle => $"{eagle.Name} flies to Mordor",
};

public record Horse(string Name);
public record Pony(string Name);
public record Eagle(string Name);

public union Steed(Horse, Pony, Eagle);
