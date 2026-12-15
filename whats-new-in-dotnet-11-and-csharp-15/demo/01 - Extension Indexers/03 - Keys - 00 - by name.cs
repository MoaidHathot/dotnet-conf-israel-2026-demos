IEnumerable<Member> fellowship =
[
    new("Gandalf", "Maia"),
    new("Frodo", "Hobbit"),
    new("Sam", "Hobbit"),
    new("Aragorn", "Man"),
    new("Legolas", "Elf"),
    new("Gimli", "Dwarf"),
];

fellowship["Legolas"].Dump();
fellowship["Gimli"].Race.Dump();

public record Member(string Name, string Race);

public static class FellowshipExtensions
{
    extension(IEnumerable<Member> members)
    {
        public Member this[string name] => members.First(member => member.Name == name);
    }
}
