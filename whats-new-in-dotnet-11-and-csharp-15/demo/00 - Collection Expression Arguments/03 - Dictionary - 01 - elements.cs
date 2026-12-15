Dictionary<string, int> ages = [with(StringComparer.OrdinalIgnoreCase), new("Frodo", 50), new("Bilbo", 111)];

ages.Dump();
new { FRODO = ages["FRODO"], bilbo = ages["bilbo"] }.Dump();

public static class Extensions
{
    extension<TKey, TValue>(Dictionary<TKey, TValue> dictionary) where TKey : notnull
    {
        public void Add(KeyValuePair<TKey, TValue> pair) => dictionary.Add(pair.Key, pair.Value);
    }
}
