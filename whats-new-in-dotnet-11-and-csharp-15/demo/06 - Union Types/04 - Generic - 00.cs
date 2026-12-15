Console.WriteLine(Describe(Climb("Caradhras")));
Console.WriteLine(Describe(Climb("Weathertop")));

static Result<int> Climb(string mountain) => mountain switch
{
    "Caradhras" => new Failure("The snow is too deep, we must go through Moria"),
    _ => mountain.Length,
};

static string Describe<T>(Result<T> result) where T : notnull => result switch
{
    T value => $"Climbed! It took {value} days",
    Failure failure => $"Failed: {failure.Reason}",
};

public record Failure(string Reason);

public union Result<T>(T, Failure) where T : notnull;
