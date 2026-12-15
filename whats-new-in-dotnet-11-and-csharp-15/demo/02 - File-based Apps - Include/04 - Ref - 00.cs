#!/usr/bin/env dotnet
#:ref lib/Palantir.cs

using Palantir;

Console.WriteLine(Stone.Gaze("Aragorn"));
Console.WriteLine($"The Palantir lives in its own assembly: {typeof(Stone).Assembly.GetName().Name}");
