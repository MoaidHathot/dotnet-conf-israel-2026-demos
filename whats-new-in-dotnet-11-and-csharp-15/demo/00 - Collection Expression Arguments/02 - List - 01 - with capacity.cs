string[] hobbits = ["Frodo", "Sam", "Merry", "Pippin"];
string[] companions = ["Gandalf", "Aragorn", "Legolas", "Gimli", "Boromir"];

List<string> fellowship = [with(capacity: hobbits.Length + companions.Length), .. hobbits];
List<Snapshot> growth = [new(fellowship.Count, fellowship.Capacity)];

foreach (var companion in companions)
{
    fellowship.Add(companion);
    growth.Add(new(fellowship.Count, fellowship.Capacity));
}

growth.Dump();

record Snapshot(int Count, int Capacity);
