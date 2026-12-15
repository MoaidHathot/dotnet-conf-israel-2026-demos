string[] hobbits = ["Frodo", "Sam", "Merry", "Pippin"];
List<string> fellowship = [.. hobbits, "Gandalf", "Aragorn", "Legolas", "Gimli", "Boromir"];
HashSet<string> wizards = ["Gandalf", "Saruman", "Radagast"];
IEnumerable<string> nazgulFriends = [];

hobbits.Dump();
fellowship.Dump();
wizards.Dump();
nazgulFriends.Dump();
