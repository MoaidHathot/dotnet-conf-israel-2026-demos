#:property Features=runtime-async=on

using System.Diagnostics;
using System.Runtime.CompilerServices;

await JourneyAsync();

var stateMachines = typeof(Program).GetNestedTypes(System.Reflection.BindingFlags.NonPublic).Count(type => typeof(IAsyncStateMachine).IsAssignableFrom(type));
Console.WriteLine($"Compiler-generated async state machines: {stateMachines}");

static async Task JourneyAsync()
{
    await Task.CompletedTask;
    await RivendellAsync();
}

static async Task RivendellAsync()
{
    await Task.CompletedTask;
    await MoriaAsync();
}

static async Task MoriaAsync()
{
    await Task.CompletedTask;

    var trace = new StackTrace();
    Console.WriteLine($"{trace.FrameCount} frames:");
    Console.WriteLine(trace);
}
