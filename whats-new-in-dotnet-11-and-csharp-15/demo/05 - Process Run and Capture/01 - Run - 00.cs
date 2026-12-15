using System.Diagnostics;

ProcessExitStatus status = Process.Run("git", ["--no-pager", "log", "--oneline", "-5"]);

status.Dump();
