#!/usr/bin/env dotnet
using System.Diagnostics;

Task<string> branch = Capture("git", "rev-parse", "--abbrev-ref", "HEAD");
Task<string> commits = Capture("git", "rev-list", "--count", "HEAD");
Task<string> lastCommit = Capture("git", "--no-pager", "log", "-1", "--format=%s (%cr)");
Task<string> changes = Capture("git", "status", "--porcelain");
Task<string> sdk = Capture("dotnet", "--version");

await Task.WhenAll(branch, commits, lastCommit, changes, sdk);

new
{
    Branch = branch.Result,
    Commits = commits.Result,
    LastCommit = lastCommit.Result,
    PendingChanges = changes.Result.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length,
    DotNetSdk = sdk.Result,
}.Dump("The Council of Elrond - repository report");

static async Task<string> Capture(string fileName, params string[] arguments)
{
    ProcessTextOutput result = await Process.RunAndCaptureTextAsync(fileName, arguments);

    return result.ExitStatus.ExitCode == 0
        ? result.StandardOutput.Trim()
        : $"(failed: {result.StandardError.Trim()})";
}
