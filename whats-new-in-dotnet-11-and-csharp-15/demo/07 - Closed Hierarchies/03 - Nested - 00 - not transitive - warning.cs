Console.WriteLine(Describe(new Gondor("Denethor")));
Console.WriteLine(Rule(new Rohan("Theoden")));

static string Describe(Realm realm) => realm switch
{
    Shire => "Green hills and second breakfasts",
    Kingdom => "A kingdom of Men",
};

static string Rule(Kingdom kingdom) => kingdom switch
{
    Gondor(var steward) => $"Ruled by the steward {steward}",
    Rohan(var king) => $"Ruled by King {king}",
};

public closed record Realm;
public record Shire : Realm;
public abstract record Kingdom : Realm;
public record Gondor(string Steward) : Kingdom;
public record Rohan(string King) : Kingdom;
