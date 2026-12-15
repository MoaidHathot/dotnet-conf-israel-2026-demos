IEnumerable<string> fellowship = ["Gandalf", "Frodo", "Sam", "Merry", "Pippin", "Aragorn", "Legolas", "Gimli", "Boromir"];

fellowship.ElementAt(2).Dump();
fellowship.At(2).Dump();

public static class FellowshipExtensions
{
    public static T At<T>(this IEnumerable<T> source, int index)
        => source.ElementAt(index);
}
