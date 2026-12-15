namespace MiddleEarth;

public static class Narrator
{
    public static void Announce(Quest quest)
        => Say($"The Council of Elrond has spoken: {quest.Goal}! From {quest.From} to {quest.To}.");

    public static void Say(string text)
        => Console.WriteLine($"[Narrator] {text}");
}
