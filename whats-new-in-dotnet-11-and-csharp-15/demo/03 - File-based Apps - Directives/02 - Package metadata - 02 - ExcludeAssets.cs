#:package System.Linq.Async@6.0.3 ExcludeAssets=compile

var heroes = await Fellowship().Where(member => member.Length > 4).ToListAsync();
heroes.Dump();

static async IAsyncEnumerable<string> Fellowship()
{
    string[] members = ["Frodo", "Sam", "Gandalf", "Aragorn", "Legolas", "Gimli"];
    foreach (var member in members)
    {
        await Task.Delay(100);
        yield return member;
    }
}
