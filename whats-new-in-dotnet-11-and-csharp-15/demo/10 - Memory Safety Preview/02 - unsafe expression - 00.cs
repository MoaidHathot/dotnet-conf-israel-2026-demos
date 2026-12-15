#:property AllowUnsafeBlocks=true
#:property LangVersion=preview
#:property Features=$(Features);updated-memory-safety-rules

Console.WriteLine($"Palantir signature: 0x{Palantir.Signature:X}");

static class Palantir
{
    public static readonly int Signature = unsafe(ReadSignature());

    static unsafe int ReadSignature()
    {
        unsafe
        {
            int raw = 0x1234;
            int* pointer = &raw;
            return *pointer;
        }
    }
}
