HashSet<string> wizards = ["Gandalf", "GANDALF", "gandalf", "Saruman", "Radagast"];
wizards.Dump("expression");

var initializer = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Gandalf", "GANDALF", "gandalf", "Saruman", "Radagast" };
initializer.Dump("initializer");

var constructor = new HashSet<string>(["Gandalf", "GANDALF", "gandalf", "Saruman", "Radagast"], StringComparer.OrdinalIgnoreCase);
constructor.Dump("constructor");
