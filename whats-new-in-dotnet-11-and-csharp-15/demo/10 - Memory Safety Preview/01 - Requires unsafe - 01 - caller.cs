#:property AllowUnsafeBlocks=true
#:property LangVersion=preview
#:property Features=$(Features);updated-memory-safety-rules

unsafe
{
    Console.WriteLine($"The Palantir shows {Palantir.Gaze()}");
}

var rules = typeof(Palantir).Module.GetCustomAttributesData().Single(a => a.AttributeType.Name == "MemorySafetyRulesAttribute");
Console.WriteLine($"[module: {rules}]");

static class Palantir
{
    public static unsafe string Gaze()
    {
        unsafe
        {
            int eyes = 1;
            int* pointer = &eyes;
            return $"{*pointer} lidless Eye";
        }
    }
}
