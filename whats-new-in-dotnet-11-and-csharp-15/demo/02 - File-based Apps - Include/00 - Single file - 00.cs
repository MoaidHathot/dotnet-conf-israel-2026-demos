Member[] fellowship =
[
    new("Frodo", Race.Hobbit),
    new("Sam", Race.Hobbit),
    new("Merry", Race.Hobbit),
    new("Pippin", Race.Hobbit),
    new("Gandalf", Race.Maia),
    new("Aragorn", Race.Man),
    new("Boromir", Race.Man),
    new("Legolas", Race.Elf),
    new("Gimli", Race.Dwarf),
];

var quest = new Quest("Destroy the One Ring", From: "Rivendell", To: "Mount Doom");

Narrator.Announce(quest);
fellowship.Dump();

public enum Race { Hobbit, Maia, Man, Elf, Dwarf }

public record Member(string Name, Race Race);

public record Quest(string Goal, string From, string To);

public static class Narrator
{
    public static void Announce(Quest quest)
        => Say($"The Council of Elrond has spoken: {quest.Goal}! From {quest.From} to {quest.To}.");

    public static void Say(string text)
        => Console.WriteLine($"[Narrator] {text}");
}
