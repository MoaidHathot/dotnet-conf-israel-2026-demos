#:property AllowUnsafeBlocks=true
#:property LangVersion=preview
#:property Features=$(Features);updated-memory-safety-rules

Console.WriteLine($"The Palantir shows {Palantir.Gaze()}");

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
