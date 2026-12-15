using System.Numerics;

new
{
    Byte = Roll<byte>(20),
    Int = Roll(20),
    Long = Roll(20L),
    ULong = Roll(100UL),
}.Dump();

static T Roll<T>(T sides) where T : IBinaryInteger<T>, IMinMaxValue<T>
    => Random.Shared.NextInteger(T.One, sides + T.One);
