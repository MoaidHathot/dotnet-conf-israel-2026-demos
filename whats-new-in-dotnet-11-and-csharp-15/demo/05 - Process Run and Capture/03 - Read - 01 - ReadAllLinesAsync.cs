using System.Diagnostics;

string[] beacons = OperatingSystem.IsWindows() ? ["-n", "4", "127.0.0.1"] : ["-c", "4", "127.0.0.1"];

using var ping = Process.Start(new ProcessStartInfo("ping", beacons)
{
    RedirectStandardOutput = true,
    RedirectStandardError = true,
})!;

await foreach (ProcessOutputLine line in ping.ReadAllLinesAsync())
{
    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] [{(line.StandardError ? "ERR" : "OUT")}] {line.Content}");
}

using var git = Process.Start(new ProcessStartInfo("git", ["rev-parse", "--abbrev-ref", "HEAD", "mount-doom"])
{
    RedirectStandardOutput = true,
    RedirectStandardError = true,
})!;

List<ProcessOutputLine> lines = await git.ReadAllLinesAsync().ToListAsync();
lines.Dump();
