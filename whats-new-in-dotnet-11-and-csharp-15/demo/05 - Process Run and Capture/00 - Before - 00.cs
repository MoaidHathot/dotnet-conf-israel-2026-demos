using System.Diagnostics;

var startInfo = new ProcessStartInfo("git", ["--no-pager", "log", "--oneline", "-5"])
{
    RedirectStandardOutput = true,
    RedirectStandardError = true,
    UseShellExecute = false,
};

using var process = Process.Start(startInfo)!;

var standardOutput = process.StandardOutput.ReadToEndAsync();
var standardError = process.StandardError.ReadToEndAsync();
await process.WaitForExitAsync();

new
{
    process.ExitCode,
    StandardOutput = await standardOutput,
    StandardError = await standardError,
}.Dump();
