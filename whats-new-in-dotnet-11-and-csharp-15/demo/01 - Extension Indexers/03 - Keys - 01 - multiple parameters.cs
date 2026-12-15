Dictionary<string, int> ages = new()
{
    ["Frodo"] = 50,
    ["Bilbo"] = 111,
    ["Aragorn"] = 87,
};

new
{
    Frodo = ages["Frodo"],
    Gollum = ages["Gollum", 589],
    Treebeard = ages["Treebeard", fallback: 9_000],
}.Dump();

public static class DictionaryExtensions
{
    extension<TKey, TValue>(IReadOnlyDictionary<TKey, TValue> dictionary)
    {
        public TValue this[TKey key, TValue fallback]
            => dictionary.TryGetValue(key, out var value) ? value : fallback;
    }
}
