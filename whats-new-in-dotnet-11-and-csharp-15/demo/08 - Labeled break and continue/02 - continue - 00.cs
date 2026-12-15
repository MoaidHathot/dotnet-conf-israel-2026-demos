string[][] middleEarth =
[
    ["Shire", "Bree", "Weathertop", "Rivendell"],
    ["Caradhras", "Moria", "Lothlorien", "Amon Hen"],
    ["Rohan", "Gondor", "Minas Morgul", "Mount Doom"],
];

journey: foreach (var region in middleEarth)
{
    foreach (var place in region)
    {
        if (place == "Caradhras")
        {
            Console.WriteLine("  The pass of Caradhras is blocked by snow, skipping this region");
            continue journey;
        }

        if (place == "Minas Morgul")
        {
            Console.WriteLine("  One does not simply walk into Mordor");
            break journey;
        }

        Console.WriteLine($"Visiting {place}");
    }
}
