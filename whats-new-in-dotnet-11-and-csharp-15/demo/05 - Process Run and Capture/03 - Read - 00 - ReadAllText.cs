using System.Diagnostics;

using var process = Process.Start(new ProcessStartInfo("git", ["rev-parse", "--abbrev-ref", "HEAD", "mount-doom"])
{
    RedirectStandardOutput = true,
    RedirectStandardError = true,
})!;

var (standardOutput, standardError) = process.ReadAllText(timeout: TimeSpan.FromSeconds(5));

new { standardOutput, standardError }.Dump();
