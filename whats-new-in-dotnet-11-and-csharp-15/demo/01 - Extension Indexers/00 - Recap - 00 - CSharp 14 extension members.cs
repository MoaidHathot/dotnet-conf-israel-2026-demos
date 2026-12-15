IEnumerable<string> fellowship = ["Gandalf", "Frodo", "Sam", "Merry", "Pippin", "Aragorn", "Legolas", "Gimli", "Boromir"];
IEnumerable<string> nazgulFriends = [];

new
{
    FellowshipIsEmpty = fellowship.IsEmpty,
    NazgulFriendsIsEmpty = nazgulFriends.IsEmpty,
    Hobbits = fellowship.Hobbits(),
    Walkers = IEnumerable<string>.Walkers,
}.Dump();

public static class FellowshipExtensions
{
    extension(IEnumerable<string> members)
    {
        public bool IsEmpty => !members.Any();

        public string[] Hobbits()
            => [.. members.Where(member => member is "Frodo" or "Sam" or "Merry" or "Pippin")];

        public static int Walkers => 9;
    }
}
