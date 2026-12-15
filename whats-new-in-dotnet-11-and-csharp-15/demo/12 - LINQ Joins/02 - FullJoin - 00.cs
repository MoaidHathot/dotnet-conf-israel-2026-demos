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

foreach (var (member, homeland) in fellowship.FullJoin(homelands, member => member.Race, homeland => homeland.Race))
{
    Console.WriteLine($"{member?.Name ?? "(nobody)",-10} <-> {homeland?.Home ?? "(no homeland)"}");
}

public record Member(string Name, string Race);
public record Homeland(string Race, string Home);
