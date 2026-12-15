using System.Diagnostics;

string[] beacons = OperatingSystem.IsWindows() ? ["-n", "30", "127.0.0.1"] : ["-c", "30", "127.0.0.1"];

int pid = Process.StartAndForget("ping", beacons);
Console.WriteLine($"Lit a beacon and walked away: PID {pid}");

if (Process.TryGetProcessById(pid, out Process? beacon))
{
    Console.WriteLine($"Still burning: {beacon.ProcessName}, started at {beacon.StartTime:T}");
    beacon.Kill();
}

Console.WriteLine($"Is PID 999999 alive? {Process.TryGetProcessById(999_999, out _)}");
