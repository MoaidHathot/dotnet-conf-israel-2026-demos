#:package System.Linq.Async@6.0.3 Aliases=Ix

extern alias Ix;

var heroes = await Fellowship().Where(member => member.Length > 4).ToListAsync();
heroes.Dump();

var count = await Ix::System.Linq.AsyncEnumerable.CountAsync(Fellowship());
Console.WriteLine($"Ix still counts {count} members, when you ask for it explicitly");

static async IAsyncEnumerable<string> Fellowship()
{
    string[] members = ["Frodo", "Sam", "Gandalf", "Aragorn", "Legolas", "Gimli"];
    foreach (var member in members)
    {
        await Task.Delay(100);
        yield return member;
    }
}
