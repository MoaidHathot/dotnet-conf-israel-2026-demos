#:property PackageId=MiddleEarth.Palantir
#:property ToolCommandName=palantir

using System.Diagnostics;
using System.Runtime.InteropServices;

ProcessTextOutput sdk = Process.RunAndCaptureText("dotnet", ["--version"]);

new Vision(
    Place: Path.GetFileName(Environment.CurrentDirectory),
    SdkHere: sdk.ExitStatus.ExitCode == 0 ? sdk.StandardOutput.Trim() : "none installed matches global.json",
    RunningOn: RuntimeInformation.FrameworkDescription).Dump();

record Vision(string Place, string SdkHere, string RunningOn);
