HashSet<string> wizards = [with(StringComparer.OrdinalIgnoreCase), "Gandalf", "GANDALF", "Saruman"];
Council.Summon(wizards);

Council.Summon((HashSet<string>)[with(StringComparer.OrdinalIgnoreCase), "Gandalf", "GANDALF", "Saruman"]);

public static class Council
{
    public static void Summon(List<string> members)
        => Console.WriteLine($"List: {members.Count} members");

    public static void Summon(HashSet<string> members)
        => Console.WriteLine($"HashSet: {members.Count} members");
}
