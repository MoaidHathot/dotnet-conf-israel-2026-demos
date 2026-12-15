Dictionary<string, int> ages = [with(StringComparer.OrdinalIgnoreCase)];
ages["Frodo"] = 50;
ages["Bilbo"] = 111;

new { FRODO = ages["FRODO"], bilbo = ages["bilbo"] }.Dump();

Dictionary<string, string> homes = [with(capacity: 100, comparer: StringComparer.OrdinalIgnoreCase)];
homes["Frodo"] = "Bag End";

new { frodo = homes["frodo"], homes.Capacity }.Dump();
