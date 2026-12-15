#!/usr/bin/env dotnet
#:ref lib/Realms.cs

using MiddleEarth;

Console.WriteLine(Describe(new Gondor("Denethor")));

static string Describe(Realm realm) => realm switch
{
    Shire => "Green hills and second breakfasts",
    Gondor(var steward) => $"Ruled by the steward {steward}",
    Mordor => "One does not simply walk into Mordor",
};

public record Rohan(string King) : Realm;
