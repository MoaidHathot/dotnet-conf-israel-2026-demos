using System.Diagnostics;

if (!OperatingSystem.IsWindows())
{
    Console.WriteLine("KillOnParentExit is Windows-only.");
    return;
}

using var beacons = Process.Start(new ProcessStartInfo("ping", ["-t", "127.0.0.1"])
{
    KillOnParentExit = true,
})!;

Console.WriteLine($"The beacons are lit! Gondor calls for aid! (PID {beacons.Id})");
Console.WriteLine("Press Enter to leave Minas Tirith...");
Console.ReadLine();
