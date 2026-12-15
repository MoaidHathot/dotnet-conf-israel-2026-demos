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

var joined = fellowship.Join(
    homelands,
    member => member.Race,
    homeland => homeland.Race,
    (member, homeland) => (member, homeland));

foreach (var (member, homeland) in joined)
{
    Console.WriteLine($"{member.Name} -> {homeland.Home}");
}

public record Member(string Name, string Race);
public record Homeland(string Race, string Home);
