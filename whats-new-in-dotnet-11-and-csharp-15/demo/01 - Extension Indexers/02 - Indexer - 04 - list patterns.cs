IEnumerable<string> fellowship = ["Gandalf", "Frodo", "Sam", "Merry", "Pippin", "Aragorn", "Legolas", "Gimli", "Boromir"];

if (fellowship is [var guide, "Frodo", .. var others, var last])
{
    Console.WriteLine($"Guided by {guide}, {others.Count} others, and {last} at the rear");
}

var description = fellowship switch
{
    [] => "Nobody left",
    [var alone] => $"{alone} walks alone",
    ["Gandalf", ..] => "Gandalf leads the way",
    _ => "Someone else leads",
};
Console.WriteLine(description);

public static class FellowshipExtensions
{
    extension<T>(IEnumerable<T> source)
    {
        public T this[int index] => source.ElementAt(index);

        public int Count => source.Count();

        public IEnumerable<T> Slice(int start, int length) => source.Skip(start).Take(length);
    }
}
