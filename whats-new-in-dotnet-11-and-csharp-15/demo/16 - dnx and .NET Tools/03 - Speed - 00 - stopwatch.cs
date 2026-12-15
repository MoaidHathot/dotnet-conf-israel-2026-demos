using System.Diagnostics;

const int Runs = 5;

Timing[] timings =
[
    Measure("dotnet", ["tool", "list", "--local"]),
    Measure("dotnet", ["dev-certs", "https", "--check"]),
    Measure("dotnet", ["dnx", "MiddleEarth.Palantir", "--source", "nupkg"]),
];

timings.Dump();

static Timing Measure(string fileName, string[] arguments)
    => new(
        $"{fileName} {string.Join(' ', arguments)}",
        NativeAotMs: Average(fileName, arguments, nativeAot: true),
        ManagedMs: Average(fileName, arguments, nativeAot: false));

static int Average(string fileName, string[] arguments, bool nativeAot)
{
    Environment.SetEnvironmentVariable("DOTNET_CLI_ENABLEAOT", nativeAot ? null : "false");
    Process.Run(fileName, arguments, silent: true);

    var stopwatch = Stopwatch.StartNew();
    for (var run = 0; run < Runs; run++)
    {
        Process.Run(fileName, arguments, silent: true);
    }

    return (int)(stopwatch.Elapsed.TotalMilliseconds / Runs);
}

record Timing(string Command, int NativeAotMs, int ManagedMs)
{
    public string Speedup => $"{(double)ManagedMs / NativeAotMs:0.0}x";
}
