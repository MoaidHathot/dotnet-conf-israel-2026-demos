#!/usr/bin/env dotnet
#:ref lib/Elves.cs Aliases=Elves
#:ref lib/Dwarves.cs Aliases=Dwarves
#:project Men/Men.csproj Aliases=Men

extern alias Elves;
extern alias Dwarves;
extern alias Men;

using ElvenRings = Elves::RingsOfPower.Ring;
using DwarvenRings = Dwarves::RingsOfPower.Ring;
using RingsOfMen = Men::RingsOfPower.Ring;

Console.WriteLine($"{ElvenRings.Count} Rings for {ElvenRings.Bearers},");
Console.WriteLine($"{DwarvenRings.Count} for {DwarvenRings.Bearers},");
Console.WriteLine($"{RingsOfMen.Count} for {RingsOfMen.Bearers},");
Console.WriteLine($"{RingsOfPower.Ring.Count} for {RingsOfPower.Ring.Bearers}");

namespace RingsOfPower
{
    public static class Ring
    {
        public static string Count => "One";
        public static string Bearers => "the Dark Lord on his dark throne";
    }
}
