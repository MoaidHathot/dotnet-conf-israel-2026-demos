#:property PublishAot=false

using System.Text.Json;

using var output = Console.OpenStandardOutput();

Console.WriteLine("JSON array:");
await JsonSerializer.SerializeAsyncEnumerable(output, MarchAsync());

Console.WriteLine();
Console.WriteLine("JSON Lines:");
await JsonSerializer.SerializeAsyncEnumerable(output, MarchAsync(), topLevelValues: true);

static async IAsyncEnumerable<Member> MarchAsync()
{
    Member[] fellowship = [new("Frodo", 50), new("Sam", 38), new("Merry", 36), new("Pippin", 28)];
    foreach (var member in fellowship)
    {
        await Task.Delay(300);
        yield return member;
    }
}

public record Member(string Name, int Age);
