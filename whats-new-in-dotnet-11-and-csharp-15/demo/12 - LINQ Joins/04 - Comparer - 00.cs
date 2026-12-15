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
    new("HOBBIT", "The Shire"),
    new("ELF", "Lothlorien"),
    new("DWARF", "Erebor"),
    new("ENT", "Fangorn"),
];

foreach (var (member, homeland) in fellowship.LeftJoin(homelands, member => member.Race, homeland => homeland.Race, StringComparer.OrdinalIgnoreCase))
{
    Console.WriteLine($"{member.Name} -> {homeland?.Home ?? "(no homeland)"}");
}

public record Member(string Name, string Race);
public record Homeland(string Race, string Home);
