string[] hobbits = ["Frodo", "Sam", "Merry", "Pippin"];

List<string> a = [with(), "Gandalf"];
List<string> b = [with(32), "Gandalf"];
List<string> c = [with(capacity: 32), "Gandalf"];
List<string> d = [with(hobbits), "Gandalf"];
List<string> e = [with(collection: hobbits), "Gandalf", .. hobbits];

ListInfo[] lists = [Describe(nameof(a), a), Describe(nameof(b), b), Describe(nameof(c), c), Describe(nameof(d), d), Describe(nameof(e), e)];
lists.Dump();

static ListInfo Describe(string name, List<string> list)
    => new(name, list.Count, list.Capacity, string.Join(", ", list));

record ListInfo(string Name, int Count, int Capacity, string Items);
