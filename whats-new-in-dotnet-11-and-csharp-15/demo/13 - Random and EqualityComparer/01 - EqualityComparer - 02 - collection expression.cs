var byFamily = EqualityComparer<Hobbit>.Create(hobbit => hobbit?.Family, StringComparer.OrdinalIgnoreCase);

HashSet<Hobbit> families =
[
    with(byFamily),
    new("Frodo", "Baggins"),
    new("Bilbo", "BAGGINS"),
    new("Sam", "Gamgee"),
    new("Merry", "Brandybuck"),
    new("Pippin", "took"),
    new("Peregrin", "Took"),
];

families.Dump();

public record Hobbit(string Name, string Family);
