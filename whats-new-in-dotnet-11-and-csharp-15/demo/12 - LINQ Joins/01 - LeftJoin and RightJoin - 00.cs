Member[] fellowship =
[
    new("Frodo", "Hobbit"),
    new("Sam", "Hobbit"),
    new("Legolas", "Elf"),
    new("Gimli", "Dwarf"),
    new("Gollum", "Stoor"),
];

Homeland[] homelands =
[
    new("Hobbit", "The Shire"),
    new("Elf", "Lothlorien"),
    new("Dwarf", "Erebor"),
    new("Ent", "Fangorn"),
];

Console.WriteLine("LeftJoin:");
foreach (var (member, homeland) in fellowship.LeftJoin(homelands, member => member.Race, homeland => homeland.Race))
{
    Console.WriteLine($"  {member.Name} -> {homeland?.Home ?? "(no homeland)"}");
}

Console.WriteLine("RightJoin:");
foreach (var (member, homeland) in fellowship.RightJoin(homelands, member => member.Race, homeland => homeland.Race))
{
    Console.WriteLine($"  {member?.Name ?? "(nobody)"} <- {homeland.Home}");
}

public record Member(string Name, string Race);
public record Homeland(string Race, string Home);
