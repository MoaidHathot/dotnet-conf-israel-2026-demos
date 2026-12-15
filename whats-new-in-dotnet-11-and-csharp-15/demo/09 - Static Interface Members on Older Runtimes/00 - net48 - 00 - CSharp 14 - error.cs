#:property TargetFramework=net48
#:property LangVersion=14
#:property PublishAot=false

using System;
using System.Runtime.InteropServices;

Console.WriteLine($"Running on {RuntimeInformation.FrameworkDescription}");
Console.WriteLine($"Is Frodo (50) of age? {IHobbit.IsOfAge(50)}");
Console.WriteLine($"Is Pippin (28) of age? {IHobbit.IsOfAge(28)}");

public interface IHobbit
{
    string Name { get; }

    public static bool IsOfAge(int age) => age >= 33;
}
