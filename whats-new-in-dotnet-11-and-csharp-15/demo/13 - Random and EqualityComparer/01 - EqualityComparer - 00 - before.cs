Hobbit[] hobbits =
[
    new("Frodo", "Baggins"),
    new("Bilbo", "Baggins"),
    new("Sam", "Gamgee"),
    new("Merry", "Brandybuck"),
    new("Pippin", "Took"),
];

var families = new HashSet<Hobbit>(new ByFamily());
foreach (var hobbit in hobbits)
{
    families.Add(hobbit);
}

families.Dump("comparer class");

var byFamily = EqualityComparer<Hobbit>.Create(
    (left, right) => left?.Family == right?.Family,
    hobbit => hobbit.Family.GetHashCode());

new HashSet<Hobbit>(hobbits, byFamily).Dump("Create(equals, getHashCode)");

public record Hobbit(string Name, string Family);

public class ByFamily : IEqualityComparer<Hobbit>
{
    public bool Equals(Hobbit? left, Hobbit? right)
        => left?.Family == right?.Family;

    public int GetHashCode(Hobbit hobbit)
        => hobbit.Family.GetHashCode();
}
