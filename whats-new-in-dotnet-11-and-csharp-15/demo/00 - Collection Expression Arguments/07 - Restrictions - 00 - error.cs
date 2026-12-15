IEnumerable<string> fellowship = [with(capacity: 9), "Frodo", "Sam"];
string[] hobbits = [with(), "Merry", "Pippin"];
Span<string> wizards = [with(), "Gandalf", "Saruman"];
List<string> rangers = ["Aragorn", with(capacity: 2)];
List<int> ages = [with(default), 87];
