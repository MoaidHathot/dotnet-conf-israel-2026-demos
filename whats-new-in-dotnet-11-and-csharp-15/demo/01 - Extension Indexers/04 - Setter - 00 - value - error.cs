string[] walkers = ["Gandalf", "Frodo", "Sam", "Merry", "Pippin", "Aragorn", "Legolas", "Gimli", "Boromir"];
int fellowship = 0b1_1111_1111;

fellowship[0] = false;
fellowship[8] = false;

walkers.Select((walker, bit) => new { Walker = walker, Walking = fellowship[bit] }).ToArray().Dump();

public static class BitExtensions
{
    extension(ref int value)
    {
        public bool this[int bit]
        {
            get => (value & (1 << bit)) != 0;
            set => value = value ? value | (1 << bit) : value & ~(1 << bit);
        }
    }
}
