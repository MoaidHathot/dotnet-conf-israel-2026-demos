using System.Diagnostics;

ProcessTextOutput result = await Process.RunAndCaptureTextAsync("git", ["--no-pager", "log", "--oneline", "-5"]);

result.Dump();
