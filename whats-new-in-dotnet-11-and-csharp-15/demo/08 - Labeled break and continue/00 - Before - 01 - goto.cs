string[][] middleEarth =
[
    ["Shire", "Bree", "Weathertop", "Rivendell"],
    ["Caradhras", "Moria", "Lothlorien", "Amon Hen"],
    ["Rohan", "Gondor", "Minas Morgul", "Mount Doom"],
];

string? hidingPlace = null;

foreach (var region in middleEarth)
{
    foreach (var place in region)
    {
        Console.WriteLine($"Searching {place}...");
        if (place == "Moria")
        {
            hidingPlace = place;
            goto Found;
        }
    }
}

Found:
Console.WriteLine($"Gollum was hiding in {hidingPlace}");
