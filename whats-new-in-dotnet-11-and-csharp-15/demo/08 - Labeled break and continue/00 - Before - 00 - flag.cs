string[][] middleEarth =
[
    ["Shire", "Bree", "Weathertop", "Rivendell"],
    ["Caradhras", "Moria", "Lothlorien", "Amon Hen"],
    ["Rohan", "Gondor", "Minas Morgul", "Mount Doom"],
];

string? hidingPlace = null;
var found = false;

foreach (var region in middleEarth)
{
    foreach (var place in region)
    {
        Console.WriteLine($"Searching {place}...");
        if (place == "Moria")
        {
            hidingPlace = place;
            found = true;
            break;
        }
    }

    if (found)
    {
        break;
    }
}

Console.WriteLine($"Gollum was hiding in {hidingPlace}");
