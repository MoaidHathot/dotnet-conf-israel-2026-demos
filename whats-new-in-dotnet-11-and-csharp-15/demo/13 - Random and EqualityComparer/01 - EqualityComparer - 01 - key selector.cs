Hobbit[] hobbits =
[
    new("Frodo", "Baggins"),
    new("Bilbo", "Baggins"),
    new("Sam", "Gamgee"),
    new("Merry", "Brandybuck"),
    new("Pippin", "Took"),
];

var byFamily = EqualityComparer<Hobbit>.Create(hobbit => hobbit?.Family);

var families = new HashSet<Hobbit>(hobbits, byFamily);
families.Dump();

new
{
    DistinctFamilies = hobbits.Distinct(byFamily).Count(),
    BagginsAmongThem = hobbits.Contains(new Hobbit("Lobelia", "Baggins"), byFamily),
}.Dump();

public record Hobbit(string Name, string Family);
