IEnumerable<string> fellowship = ["Gandalf", "Frodo", "Sam", "Merry", "Pippin", "Aragorn", "Legolas", "Gimli", "Boromir"];

fellowship[2].Dump();
fellowship[^1].Dump();
fellowship[1..5].Dump();

public static class FellowshipExtensions
{
    extension<T>(IEnumerable<T> source)
    {
        public T this[int index] => source.ElementAt(index);

        public int Count => source.Count();

        public IEnumerable<T> Slice(int start, int length) => source.Skip(start).Take(length);
    }
}
