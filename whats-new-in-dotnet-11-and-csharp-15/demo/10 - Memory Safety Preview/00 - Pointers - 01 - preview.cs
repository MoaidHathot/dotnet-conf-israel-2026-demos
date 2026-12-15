#:property AllowUnsafeBlocks=true
#:property LangVersion=preview

int rings = 20;
int* pointer = &rings;

Console.WriteLine($"The rings live at 0x{(nint)pointer:X}");

unsafe
{
    Console.WriteLine($"There were {*pointer} rings of power");
}
