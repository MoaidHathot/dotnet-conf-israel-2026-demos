using System.Diagnostics;

ProcessTextOutput result = Process.RunAndCaptureText("git", ["switch", "mount-doom"]);

result.Dump();
