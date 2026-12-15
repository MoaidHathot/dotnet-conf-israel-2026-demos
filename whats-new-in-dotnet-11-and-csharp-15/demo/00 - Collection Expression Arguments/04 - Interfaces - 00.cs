IList<string> fellowship = [with(capacity: 9), "Frodo", "Sam"];
ICollection<string> hobbits = [with(capacity: 4), "Merry", "Pippin"];
IReadOnlyList<string> wizards = [with(), "Gandalf", "Saruman"];

fellowship.Dump("IList<string>");
hobbits.Dump("ICollection<string>");
wizards.Dump("IReadOnlyList<string>");
