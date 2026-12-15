string[][] middleEarth =
[
    ["Shire", "Bree", "Weathertop", "Rivendell"],
    ["Caradhras", "Moria", "Lothlorien", "Amon Hen"],
    ["Rohan", "Gondor", "Minas Morgul", "Mount Doom"],
];

string? hidingPlace = null;

search: foreach (var region in middleEarth)
{
    foreach (var place in region)
    {
        Console.WriteLine($"Searching {place}...");
        if (place == "Moria")
        {
            hidingPlace = place;
            break search;
        }
    }
}

Console.WriteLine($"Gollum was hiding in {hidingPlace}");
