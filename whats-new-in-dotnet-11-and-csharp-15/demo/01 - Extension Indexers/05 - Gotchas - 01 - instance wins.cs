List<string> fellowship = ["Gandalf", "Frodo", "Sam", "Merry", "Pippin", "Aragorn", "Legolas", "Gimli", "Boromir"];

fellowship[1].Dump();
fellowship["Aragorn"].Dump();

public static class ListExtensions
{
    extension<T>(List<T> list)
    {
        public T this[int index] => throw new InvalidOperationException("The extension indexer is never chosen");

        public int this[T item] => list.IndexOf(item);
    }
}
