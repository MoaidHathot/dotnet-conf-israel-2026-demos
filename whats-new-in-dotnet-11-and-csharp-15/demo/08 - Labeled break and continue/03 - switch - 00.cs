string[] plans = ["walk", "walk", "second breakfast", "walk", "eagles", "walk"];
var day = 0;

march: while (day < plans.Length)
{
    day++;
    switch (plans[day - 1])
    {
        case "walk":
            Console.WriteLine($"Day {day}: walking...");
            break;

        case "second breakfast":
            Console.WriteLine($"Day {day}: what about second breakfast?");
            continue;

        case "eagles":
            Console.WriteLine($"Day {day}: The Eagles are coming!");
            break march;
    }

    Console.WriteLine("  ...and the sun sets");
}

Console.WriteLine($"Arrived on day {day}");
