Age frodo = 50;
Age bilbo = 111;
Age tom = "Eldest";

Age[] ages = [frodo, bilbo, tom];
ages.Dump();

foreach (var age in ages)
{
    Console.WriteLine(Describe(age));
}

static string Describe(Age age) => age switch
{
    111 => "Eleventy-one!",
    int years => $"{years} years",
    string title => $"{title}, older than the rivers and the trees",
};

public union Age(int, string);
