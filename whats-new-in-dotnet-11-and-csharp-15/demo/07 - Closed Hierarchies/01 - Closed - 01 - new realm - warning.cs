Console.WriteLine(Describe(new Shire()));
Console.WriteLine(Describe(new Gondor("Denethor")));
Console.WriteLine(Describe(new Mordor()));
Console.WriteLine(Describe(new Rohan("Theoden")));

static string Describe(Realm realm) => realm switch
{
    Shire => "Green hills and second breakfasts",
    Gondor(var steward) => $"Ruled by the steward {steward}",
    Mordor => "One does not simply walk into Mordor",
};

public closed record Realm;
public record Shire : Realm;
public record Gondor(string Steward) : Realm;
public record Mordor : Realm;
public record Rohan(string King) : Realm;
