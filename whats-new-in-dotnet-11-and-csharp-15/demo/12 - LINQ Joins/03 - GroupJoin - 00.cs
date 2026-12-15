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

foreach (IGrouping<Homeland, Member> group in homelands.GroupJoin(fellowship, homeland => homeland.Race, member => member.Race))
{
    Console.WriteLine($"{group.Key.Home}: {string.Join(", ", group.Select(member => member.Name))}");
}

public record Member(string Name, string Race);
public record Homeland(string Race, string Home);
