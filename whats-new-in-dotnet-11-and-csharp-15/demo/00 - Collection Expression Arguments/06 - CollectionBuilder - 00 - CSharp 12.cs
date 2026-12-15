using System.Collections;
using System.Runtime.CompilerServices;

Fellowship fellowship = ["Gandalf", "Samwise Gamgee", "Frodo Baggins", "Peregrin Took", "Meriadoc Brandybuck", "Aragorn", "Boromir", "Legolas", "Gimli"];
fellowship.Dump(fellowship.Name);

[CollectionBuilder(typeof(FellowshipBuilder), nameof(FellowshipBuilder.Create))]
public class Fellowship : IEnumerable<string>
{
    private readonly List<string> _members;

    public Fellowship(string name, int capacity)
        => (Name, _members) = (name, new List<string>(capacity));

    public string Name { get; }
    public int Length => _members.Count;

    public void Add(string member)
        => _members.Add(member);

    public IEnumerator<string> GetEnumerator()
        => _members.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator()
        => GetEnumerator();
}

public static class FellowshipBuilder
{
    public static Fellowship Create(ReadOnlySpan<string> members)
    {
        var fellowship = new Fellowship("The Fellowship of the Ring", members.Length);
        foreach (var member in members)
        {
            fellowship.Add(member);
        }

        return fellowship;
    }
}
