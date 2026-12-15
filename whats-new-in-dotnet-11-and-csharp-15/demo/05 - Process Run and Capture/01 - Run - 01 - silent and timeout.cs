using System.Diagnostics;

ProcessExitStatus quiet = Process.Run("git", ["--no-pager", "log", "--oneline", "-5"], silent: true);
quiet.Dump("silent");

string[] beacons = OperatingSystem.IsWindows() ? ["-n", "10", "127.0.0.1"] : ["-c", "10", "127.0.0.1"];
ProcessExitStatus impatient = Process.Run("ping", beacons, silent: true, timeout: TimeSpan.FromSeconds(2));
impatient.Dump("timeout");
